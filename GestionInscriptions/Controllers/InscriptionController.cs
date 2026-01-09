using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionInscriptions.Data;
using GestionInscriptions.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionInscriptions.Controllers
{
    public class InscriptionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<InscriptionController> _logger;

        public InscriptionController(ApplicationDbContext context, ILogger<InscriptionController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        public async Task<IActionResult> Create()
        {
            var etudiants = await _context.Etudiants
                .Select(e => new SelectListItem { Value = e.Matricule, Text = e.Matricule + " - " + e.Nom + " " + e.Prenom })
                .ToListAsync();
            ViewBag.Etudiants = etudiants;
            ViewBag.Classes = new SelectList(await _context.Classes.ToListAsync(), "Code", "Libelle");
            ViewBag.AnneesScolaires = new SelectList(await _context.AnneesScolaires.ToListAsync(), "Code", "Libelle");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Inscription inscription)
        {
            if (ModelState.IsValid)
            {
                var inscriptionExistante = await _context.Inscriptions
                    .FirstOrDefaultAsync(i => 
                        i.MatriculeEtudiant == inscription.MatriculeEtudiant &&
                        i.CodeClasse == inscription.CodeClasse &&
                        i.CodeAnneeScolaire == inscription.CodeAnneeScolaire);

                if (inscriptionExistante != null)
                {
                    ModelState.AddModelError("", "Cet étudiant est déjà inscrit dans cette classe pour cette année scolaire.");
                    var etudsErr = await _context.Etudiants
                        .Select(e => new SelectListItem { Value = e.Matricule, Text = e.Matricule + " - " + e.Nom + " " + e.Prenom })
                        .ToListAsync();
                    ViewBag.Etudiants = new SelectList(etudsErr, "Value", "Text", inscription.MatriculeEtudiant);
                    ViewBag.Classes = new SelectList(await _context.Classes.ToListAsync(), "Code", "Libelle", inscription.CodeClasse);
                    ViewBag.AnneesScolaires = new SelectList(await _context.AnneesScolaires.ToListAsync(), "Code", "Libelle", inscription.CodeAnneeScolaire);
                    return View(inscription);
                }

                try
                {
                    inscription.DateInscription = DateTime.SpecifyKind(inscription.DateInscription, DateTimeKind.Utc);
                    _context.Add(inscription);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Inscription enregistrée avec succès!";
                    return RedirectToAction(nameof(Create));
                }
                catch (DbUpdateException dbEx)
                {
                    _logger.LogError(dbEx, "Erreur lors de l'enregistrement de l'inscription.");
                    ModelState.AddModelError(string.Empty, "Erreur lors de l'enregistrement en base de données: " + dbEx.GetBaseException().Message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erreur inattendue lors de l'enregistrement de l'inscription.");
                    ModelState.AddModelError(string.Empty, "Erreur inattendue: " + ex.GetBaseException().Message);
                }
            }

            ViewBag.Etudiants = new SelectList(await _context.Etudiants.ToListAsync(), "Matricule", "Nom", inscription.MatriculeEtudiant);
            ViewBag.Classes = new SelectList(await _context.Classes.ToListAsync(), "Code", "Libelle", inscription.CodeClasse);
            ViewBag.AnneesScolaires = new SelectList(await _context.AnneesScolaires.ToListAsync(), "Code", "Libelle", inscription.CodeAnneeScolaire);
            return View(inscription);
        }

        public async Task<IActionResult> ListeParClasse()
        {
            ViewBag.Classes = new SelectList(await _context.Classes.ToListAsync(), "Code", "Libelle");
            ViewBag.AnneesScolaires = new SelectList(await _context.AnneesScolaires.ToListAsync(), "Code", "Libelle");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ListeParClasse(string codeClasse, string codeAnneeScolaire)
        {
            ViewBag.Classes = new SelectList(await _context.Classes.ToListAsync(), "Code", "Libelle", codeClasse);
            ViewBag.AnneesScolaires = new SelectList(await _context.AnneesScolaires.ToListAsync(), "Code", "Libelle", codeAnneeScolaire);

            if (string.IsNullOrEmpty(codeClasse) || string.IsNullOrEmpty(codeAnneeScolaire))
            {
                ViewBag.Error = "Veuillez sélectionner une classe et une année scolaire.";
                return View();
            }

            var inscriptions = await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnneeScolaire)
                .Where(i => i.CodeClasse == codeClasse && i.CodeAnneeScolaire == codeAnneeScolaire)
                .OrderBy(i => i.Etudiant!.Nom)
                .ToListAsync();

            ViewBag.Inscriptions = inscriptions;
            ViewBag.ClasseSelectionnee = await _context.Classes.FindAsync(codeClasse);
            ViewBag.AnneeSelectionnee = await _context.AnneesScolaires.FindAsync(codeAnneeScolaire);

            return View();
        }
    }
}
