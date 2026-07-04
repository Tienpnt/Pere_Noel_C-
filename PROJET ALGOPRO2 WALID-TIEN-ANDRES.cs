using System;

namespace AuPaysDuPereNoel
{
    // ============= ENUMS ET STRUCTURES =============

    public enum TypeCadeau
    {
        // A REMPLIR
        // A_W_T: Liste des types de cadeaux possibles selon l'âge de l'enfant
        Nounours,
        Tricycle,
        Jumelles,
        AbonnementGeekyJunior,
        Ordinateur,

    }
    public enum Continent
    {
        // A REMPLIR
        // A_W_T: Continent d'origine de la lettre envoyée
        Europe,
        Asie,
        Afrique,
        Amerique,
        Oceanie
    }

    public enum StatutEmploye
    {
        // A_W_T: Indique si un employé travaille, attend ou se repose
        EnTravail,
        EnAttente,
        EnRepos
    }
    
    // ============= CLASSE LETTRE =============

    public class Lettre
    {
        public string NomEnfant { get; set; } // A_W_T: Nom de l'enfant
        public string Adresse { get; set; } // A_W_T: Adresse complète
        public Continent Continent { get; set; } // A_W_T: Continent d'origine
        public int Age { get; set; } // A_W_T: Âge utilisé pour déterminer le cadeau

        public Lettre(string nom, string adresse, Continent continent, int age)
        {
            // A REMPLIR
            // A_W_T: Initialisation d'une nouvelle lettre
            NomEnfant = nom;
            Adresse = adresse;
            Continent = continent;
            Age = age;

        }

        // Méthodes statiques utilitaires
        public static TypeCadeau DeterminerTypeCadeau(int age)
        {
            // A REMPLIR
            // A_W_T: on utilise ici des cas des if pour que chaque chaque cadeau match l'age

            if (age >= 16 && age <= 18)
            {
                return TypeCadeau.Ordinateur;
            }
            else if (age >= 11 && age <= 15)
            {
                return TypeCadeau.AbonnementGeekyJunior;
            }
            else if (age >= 6 && age <= 10)
            {
                return TypeCadeau.Jumelles;
            }
            else if (age >= 3 && age <= 5)
            {
                return TypeCadeau.Tricycle;
            }
            else if (age >= 0 && age <= 2)
            {
                return TypeCadeau.Nounours;
            }
            else
            {
                throw new ArgumentException("Age non valide");
            }
        }

        public static int ObtenirDureeFabrication(int age)
        {
            // A REMPLIR
            // A_W_T: on utilise ici des cas des if parce que chaque cadeau a une duree specifiquea fabriquer
            // A_W_T: et on bien precise les cadeaux pour chaque duree comme ca on voit tout clairement

            if (age >= 16 && age <= 18)
            {
                // Ordinateur 
                return 10;
            }
            else if (age >= 11 && age <= 15)
            {
                // AbonnementGeekyJunior
                return 1;
            }
            else if (age >= 6 && age <= 10)
            {
                // Jumelles
                return 6;
            }
            else if (age >= 3 && age <= 5)
            {
                // Tricycle
                return 4;
            }
            else if (age >= 0 && age <= 2)
            {
                // Nounours
                return 3;
            }
            else
            {
                throw new ArgumentException("Age non valide");
            }
        }

        // Propriétés d'instance pour faciliter l'accès
        public TypeCadeau TypeCadeau
        {
            get
            {
                return DeterminerTypeCadeau(Age);
            }
        }
        public int DureeFabrication
        {
            get
            {
                return ObtenirDureeFabrication(Age);
            }
        }
    }

    // ============= CLASSE LUTIN =============

    public class Lutin
    {
        public int Id { get; set; } // A_W_T: Identifiant du lutin
        public StatutEmploye Statut { get; set; } // A_W_T: Statut actuel
        /* Code précédent:  public Lettre LettreEnCours { get; set; } */
        public Lettre? LettreEnCours { get; set; } // A_W_T: Lettre en fabrication
        public int HeuresRestantes { get; set; } // A_W_T: Temps restant

        public Lutin(int id)
        {
            // A REMPLIR
            // A_W_T: Création d'un lutin en attente
            this.Id = id;
            this.Statut = StatutEmploye.EnAttente;
            this.LettreEnCours = null;
            this.HeuresRestantes = 0;
        }

        public void CommencerFabrication(Lettre lettre)
        {
            // A REMPLIR
            // A_W_T: Le lutin commence la fabrication d’un cadeau
            this.Statut = StatutEmploye.EnTravail;
            this.LettreEnCours = lettre;
            this.HeuresRestantes = lettre.DureeFabrication;
        }

        /* Code précédent:  public Lettre Travailler() */
        public Lettre? Travailler()
        {
            // A_W_T: Si le lutin ne travaille pas, rien à faire
            if (Statut != StatutEmploye.EnTravail || LettreEnCours == null)
                return null;

            HeuresRestantes--; // A_W_T: Une heure passe

            if (HeuresRestantes <= 0)
            {
                // A_W_T: Fin de fabrication
                Lettre lettreTerminee = LettreEnCours;
                LettreEnCours = null;
                Statut = StatutEmploye.EnAttente;
                return lettreTerminee;
            }

            return null; // A_W_T: Cadeau pas encore fini
        }
    }

    // ============= CLASSE NAIN =============
    public class Nain
    {
        public int Id { get; set; } // A_W_T: _Identifiant
        public StatutEmploye Statut { get; set; } // A_W_T: Statut du nain
        /* Code précédent:  public Lettre LettreEnCours { get; set; } */
        public Lettre? LettreEnCours { get; set; } // A_W_T: La lettre à emballer
        public int HeuresRestantes { get; set; } // A_W_T: Temps restant

        public Nain(int id)
        {
            // A REMPLIR
            // A_W_T: Création d'un nain en attente
            this.Id = id;
            this.Statut = StatutEmploye.EnAttente;
            this.LettreEnCours = null;
            this.HeuresRestantes = 0;
        }
        public void CommencerEmballage(Lettre lettre)
        {
            // A REMPLIR
            // A_W_T: Le nain commence l'emballage d’un cadeau
            this.LettreEnCours = lettre;
            this.HeuresRestantes = 2; // Emballage = 2h
            this.Statut = StatutEmploye.EnTravail;
        }

        /* Code précédent:  public Lettre Travailler() */
        public Lettre? Travailler()
        {
            if (Statut != StatutEmploye.EnTravail || LettreEnCours == null)
                return null;

            HeuresRestantes--;

            if (HeuresRestantes <= 0)
            {
                Lettre lettreTerminee = LettreEnCours;
                LettreEnCours = null;
                Statut = StatutEmploye.EnAttente;
                return lettreTerminee;
            }

            return null;
        }
    }

    // ============= CLASSE TRAINEAU =============

    public class Traineau
    {
        public Continent Continent { get; set; } // A_W_T: Destination du traineau
        /* Code précédent: public Stack<Lettre> Lettres { get; set; }*/
        public MyStack<Lettre> Lettres { get; set; } // A_W_T: Lettres chargées
        public int CapaciteMax { get; set; } // A_W_T: Capacité maximale
        public bool EnVoyage { get; set; } // A_W_T: Etat du traineau
        public int HeuresVoyageRestantes { get; set; } // A_W_T: Temps restant

        public Traineau(Continent continent, int capacite)
        {
            // A REMPLIR
            // A_W_T: Initialisation du traineau
            this.Continent = continent;
            this.Lettres = new MyStack<Lettre>();
            this.CapaciteMax = capacite;
            this.EnVoyage = false;
            this.HeuresVoyageRestantes = 0;
        }
        public bool PeutCharger()   //Est-ce que l'on peut charger le traineau ?
        {
            // A REMPLIR
            // A_W_T: Vrai si le traineau n'est pas plein et pas en voyage
            if (Lettres.Count < CapaciteMax && !EnVoyage)
            {
                return true;
            }

            return false;
        }

        public void ChargerLettre(Lettre lettre)    // charger le traineau si c'est possible
        {
            // A REMPLIR
            if (Lettres.Count >= CapaciteMax)
            {
                Console.WriteLine("Le traineau est plein !");
                return;
            }

            Lettres.Push(lettre);
        }

        public bool EstPlein()  // Le traineau est-il plein ?
        {
            // A REMPLIR
            // A_W_T: Vrai si la capacité max est atteinte
            if (Lettres.Count == CapaciteMax)
            {
                return true;
            }

            return false;
        }

        public void PartirEnVoyage()    // Le départ du traineau.
        {
            // A_W_T: Le traineau part uniquement s'il contient des lettres
            if (Lettres.Count > 0)
            {
                EnVoyage = true;
                HeuresVoyageRestantes = 6; // A_W_T: Durée fixe d'un voyage
            }
        }

        /* Code précédent:  public MyList<Lettre> AvancerVoyage() */
        public MyList<Lettre>? AvancerVoyage()
        {
            if (!EnVoyage) return null;

            HeuresVoyageRestantes--;

            if (HeuresVoyageRestantes <= 0)
            {
                // Retour de voyage, décharger les lettres
                // A_W_T: Le voyage est terminé, on livre les lettres
                MyList<Lettre> lettresLivrees = Lettres.ToList(); // Transforme une pile en Liste
                Lettres.Clear();
                EnVoyage = false;
                return lettresLivrees;
            }

            return null;
        }
    }

    // ============= CLASSE ELFE =============

    public class Elfe
    {
        public int Id { get; set; } // A_W_T: Id de l'elfe
        public Continent Continent { get; set; } // A_W_T: Continent qu'il gère
        public Traineau Traineau { get; set; } // A_W_T: Traineau associé

        public Elfe(int id, Continent continent, int capaciteTraineau)
        {
            // A REMPLIR
            // A_W_T: Initialisation de l'elfe et son traineau
            this.Id = id;
            this.Continent = continent;
            this.Traineau = new Traineau(continent, capaciteTraineau);

        }

        public bool PeutRecevoirLettre()
        {
            // A_W_T: Peut-il ajouter une lettre ?
            return Traineau.PeutCharger();
        }

        public void RecevoirLettre(Lettre lettre)
        {
            // A_W_T: Ajoute une lettre au traineau
            Traineau.ChargerLettre(lettre);

            // Si le traîneau est plein, partir en voyage
            if (Traineau.EstPlein())
            {
                Traineau.PartirEnVoyage();
            }
        }
    }

    // ============= CLASSE ENTREPOT =============

    public class Entrepot
    {
        public Continent Continent { get; set; } // A_W_T: Continent de l'entrepôt
        /* Code précédent:  public Stack<Lettre> Lettres { get; set; } */
        public MyStack<Lettre> Lettres { get; set; } // A_W_T: Stock de lettres livrées

        public Entrepot(Continent continent)
        {
            Continent = continent;
            /* Code précédent: Lettres = new Stack<Lettre>(); */
            Lettres = new MyStack<Lettre>();
        }

        public void AjouterLettres(MyList<Lettre> lettres)
        {
            // A_W_T: Ajoute toutes les lettres livrées au stock
            /* Code précédent:  
            foreach (Lettre lettre in lettres)
             {
                 Lettres.Push(lettre);
             }
             */

            Node<Lettre>? current = lettres.Head();
            while (current != null)
            {
                Lettres.Push(current.Valeur);
                current = current.Next;
            }

        }


        public int[] GetStatistiques()
        {
            // Tableau indexé par TypeCadeau (0=Nounours, 1=Tricycle, etc.)
            int[] stats = new int[5];

            /* Code précédent: 
            foreach (Lettre lettre in Lettres)
            {
                stats[(int)lettre.TypeCadeau]++;
            }
            */

            Node<Lettre>? current = Lettres.ToList().Head();
            while (current != null)
            {
                stats[(int)current.Valeur.TypeCadeau]++;
                current = current.Next;
            }

            return stats;
        }
    }

    // ============= CLASSE SIMULATION =============

    public class Simulation // La classe qui gère la simulation.
    {
        // Paramètres configurables
        public int NbLutins { get; set; }
        public int NbNains { get; set; }
        public int NbEnfants { get; set; }
        public int NbLettresParHeure { get; set; }
        public int NbJouetParTraineau { get; set; }

        // Personnel
        /* Code précédent:
        public List<Lutin> Lutins { get; set; }
        public List<Nain> Nains { get; set; }
        public List<Elfe> Elfes { get; set; }
        */
        public MyList<Lutin> Lutins { get; set; }
        public MyList<Nain> Nains { get; set; }
        public MyList<Elfe> Elfes { get; set; }

        // Files et piles
        /* Code précédent: 
        public Stack<Lettre> BureauPereNoel { get; set; }
        public Queue<Lettre> FileAttenteFabrication { get; set; }
        public Queue<Lettre> FileAttenteEmballage { get; set; }
        public Queue<Lettre>[] FilesAttenteContinents { get; set; }
        */
        public MyStack<Lettre> BureauPereNoel { get; set; }
        public MyQueue<Lettre> FileAttenteFabrication { get; set; }
        public MyQueue<Lettre> FileAttenteEmballage { get; set; }
        public MyQueue<Lettre>[] FilesAttenteContinents { get; set; }
        // Entrepôts (un par continent, indexé par l'enum Continent)
        public Entrepot[] Entrepots { get; set; }

        // Temps et coûts
        public int HeureActuelle { get; set; }
        public int JourActuel { get; set; }
        public double CoutTotal { get; set; }
        /* Code précédent: public List<double> CoutsParHeure { get; set; } */
        public MyList<double> CoutsParHeure { get; set; }

        // Gestion du personnel
        public int DerniereModificationLutins { get; set; }
        public int DerniereModificationNains { get; set; }

        // Générateur aléatoire
        private Random random;

        // La mise en route de la simulation avec la mise à jour de tous les paramètres.
        public Simulation(int nbLutins, int nbNains, int nbEnfants, int nbLettresParHeure, int nbJouetParTraineau)
        {
            NbLutins = nbLutins;
            NbNains = nbNains;
            NbEnfants = nbEnfants;
            NbLettresParHeure = nbLettresParHeure;
            NbJouetParTraineau = nbJouetParTraineau;

            random = new Random();
            HeureActuelle = 0;  // Commence à 0, après le premier AvancerUneHeure() devient 1
            JourActuel = 1;
            CoutTotal = 0;
            /* Code précédent: CoutsParHeure = new List<double>(); */
            CoutsParHeure = new MyList<double>();
            DerniereModificationLutins = -12;   // Pour bien gérer le fait qu'on ne peut recruter des lutins pendant 12 heures si on en a mis en repos.
            DerniereModificationNains = -24;    // Pour bien gérer le fait qu'on ne peut recruter des nains pendant 24 heures si on en a mis en repos.

            // Initialiser les lutins
            Lutins = new MyList<Lutin>();
            for (int i = 0; i < nbLutins; i++)
            {
                /* Code précédent:  Lutins.Add(new Lutin(i + 1));*/
                Lutins.AddLast(new Lutin(i + 1));
            }

            // Initialiser les nains
            Nains = new MyList<Nain>();
            for (int i = 0; i < nbNains; i++)
            {
                /* Code précédent:  Nains.Add(new Nain(i + 1));*/
                Nains.AddLast(new Nain(i + 1));
            }

            // Initialiser les elfes (5, un par continent)
            Elfes = new MyList<Elfe>();
            int elfId = 1;
            foreach (Continent continent in Enum.GetValues(typeof(Continent)))
            {
                /* Code précédent: Elfes.Add(new Elfe(elfId++, continent, nbJouetParTraineau));*/
                Elfes.AddLast(new Elfe(elfId++, continent, nbJouetParTraineau));
            }

            // Initialiser les structures de données
            /* Code précédent: 
            BureauPereNoel = new Stack<Lettre>();
            FileAttenteFabrication = new Queue<Lettre>();
            FileAttenteEmballage = new Queue<Lettre>();

            FilesAttenteContinents = new Queue<Lettre>[5];
            for (int i = 0; i < 5; i++)
            {
                FilesAttenteContinents[i] = new Queue<Lettre>();
            }
            */

            BureauPereNoel = new MyStack<Lettre>();
            FileAttenteFabrication = new MyQueue<Lettre>();
            FileAttenteEmballage = new MyQueue<Lettre>();

            FilesAttenteContinents = new MyQueue<Lettre>[5];
            for (int i = 0; i < 5; i++)
            {
                FilesAttenteContinents[i] = new MyQueue<Lettre>();
            }

            Entrepots = new Entrepot[5];
            for (int i = 0; i < 5; i++)
            {
                Entrepots[i] = new Entrepot((Continent)i);
            }

            // Générer toutes les lettres
            GenererLettres();
        }
        private void GenererLettres()
        {
            string[] prenoms = { "Alice", "Bob", "Charlie", "Diana", "Emma", "Frank", "Grace", "Hugo",
                               "Iris", "Jack", "Kate", "Leo", "Marie", "Nathan", "Olivia", "Paul" };
            string[] villes = { "Paris", "Londres", "Tokyo", "New York", "Sydney", "Le Caire",
                              "Berlin", "Rome", "Pékin", "Rio", "Moscou", "Toronto" };

            MyList<Lettre> toutesLesLettres = new MyList<Lettre>();

            for (int i = 0; i < NbEnfants; i++)
            {
                string nom = prenoms[random.Next(prenoms.Length)] + i;
                string adresse = villes[random.Next(villes.Length)];
                Continent continent = (Continent)random.Next(5);
                int age = random.Next(0, 19);

                /* Code précédent:  toutesLesLettres.Add(new Lettre(nom, adresse, continent, age)); */
                toutesLesLettres.AddLast(new Lettre(nom, adresse, continent, age));
            }

            /* Cod:
            // Mélanger les lettres (algorithme Fisher-Yates)           
            for (int i = toutesLesLettres.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                Lettre temp = toutesLesLettres[i];
                toutesLesLettres[i] = toutesLesLettres[j];
                toutesLesLettres[j] = temp;
            } */

            Lettre[] tousLesLettresArray = toutesLesLettres.ToArray();

            // Mélanger les lettres (algorithme Fisher-Yates)
            for (int i = tousLesLettresArray.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                Lettre temp = tousLesLettresArray[i];
                tousLesLettresArray[i] = tousLesLettresArray[j];
                tousLesLettresArray[j] = temp;
            }

            //Je retourne au Foreach parce que on a transformé la liste chainée en Array pour pouvoir utiliser 
            //Algoritmes de Fisher_Yates
            foreach (Lettre lettre in tousLesLettresArray)
            {
                BureauPereNoel.Push(lettre);
            }
        }

        public void AvancerUneHeure()
        {
            // A REMPLIR

            //A_W_T: Chaque heure qui passe fait augmenter l'heure actuelle d'une heure..
            HeureActuelle++;
            //Toutes les 12 heures, incrémentez le jour (JourActuel).
            if (HeureActuelle % 12 == 0)
                JourActuel++;

            /* A_W_T: Ajouter de nouvelles lettres à la file de fabrication
            Parce qu'on ne traite que pendant une heure, on fait tourner la boucle tant que :
            - Le nombre de tours effectués est inférieur à NbLettresParHeure
            - et il reste des lettres dans BureauPereNoel.
            Si l'une des deux conditions n'est plus vraie, la boucle s'arrête, même s'il reste encore des lettres.
            
            Résultat de chaque itération de la boucle :
            - On prend la lettre au sommet de MyStack et on la supprime de MyStack.
           -  On met la lettre dans FileAttenteFabrication pour que les Lutins commencent à fabriquer le cadeau.
            
            Complexité : O(n)
            */
            for (int i = 0; i < NbLettresParHeure && BureauPereNoel.Count > 0; i++)
            {
                Lettre lettre = BureauPereNoel.Pop();
                FileAttenteFabrication.Enqueue(lettre);
            }

            /* A_W_T: Lutins travaillent sur les lettres
            On parcourt chaque lutin dans la liste Lutins. Chaque lutin est un objet séparé avec son propre état.
            Si le lutin est en attente et qu'il reste des lettres dans FileAttenteFabrication :
            - On prend la première lettre de la file d'attente.
            - On la donne au lutin pour qu'il commence à travailler dessus.
            
            Ensuite, le lutin travaille pendant 1 heure.
            
            À la fin, on vérifie si la lettre est terminée :
            - Si elle n'est pas terminée, elle reste avec le lutin pour continuer l'heure suivante.
            - Si elle est terminée, elle est ajoutée à FileAttenteEmballage pour que les nains puissent la traiter.

            Complexité : O(n)

            */
            Node<Lutin>? currentLutinTravail = Lutins.Head();
            while (currentLutinTravail != null)
            {
                Lutin lutin = currentLutinTravail.Valeur;

                if (lutin.Statut == StatutEmploye.EnAttente && FileAttenteFabrication.Count > 0)
                {
                    Lettre lettre = FileAttenteFabrication.Dequeue();
                    lutin.CommencerFabrication(lettre);
                }

                Lettre lettreterminee = lutin.Travailler();
                if (lettreterminee != null)
                {
                    FileAttenteEmballage.Enqueue(lettreterminee);
                }

                currentLutinTravail = currentLutinTravail.Next;
            }
            /* A_W_T: Nains travaillent sur l'emballage
            Faites comme Lutin.
            Si le lettre est emballé, il est mis en FilesAttenteContinents pour que les elfes le récupèrent en vue de la livraison.

            Complexité : O(n)

            */
            Node<Nain>? currentNainTravail = Nains.Head();
            while (currentNainTravail != null)
            {
                Nain nain = currentNainTravail.Valeur;

                if (nain.Statut == StatutEmploye.EnAttente && FileAttenteEmballage.Count > 0)
                {
                    Lettre lettre = FileAttenteEmballage.Dequeue();
                    nain.CommencerEmballage(lettre);
                }

                Lettre emballe = nain.Travailler();
                if (emballe != null)
                {
                    // Envoyer aux elfes du continent correspondant
                    FilesAttenteContinents[(int)emballe.Continent].Enqueue(emballe);
                }

                currentNainTravail = currentNainTravail.Next;
            }


            /* A_W_T: Elfes chargent les traîneaux
            Chargement du traîneau :
            Si le traîneau de l’elfe n’est pas en voyage et qu’il reste des lettres dans FilesAttenteContinents,
            l’elfe peut charger des lettres dans le traîneau. Tant que le traîneau peut encore recevoir des lettres 
            et que la file n’est pas vide :
            - Prendre la première lettre dans la file correspondant au continent de l’elfe.
            - L’ajouter dans le traîneau.
           
            Traîneau en voyage :
            - Si le traîneau est en voyage ou que la file est vide, l’elfe avance le voyage d’une heure.
            - Si le voyage est terminé (toutes les lettres livrées), retourner la liste des lettres livrées. 
            Ajouter ces lettres dans l’entrepôt correspondant Entrepots[continent].
            
            Complexité : O(n)
            */

            Node<Elfe>? currentElfeTravail = Elfes.Head();
            while (currentElfeTravail != null)
            {
                Elfe elfe = currentElfeTravail.Valeur;

                if (!elfe.Traineau.EnVoyage && FilesAttenteContinents[(int)elfe.Continent].Count > 0)
                {
                    while (elfe.PeutRecevoirLettre() && FilesAttenteContinents[(int)elfe.Continent].Count > 0)
                    {
                        Lettre l = FilesAttenteContinents[(int)elfe.Continent].Dequeue();
                        elfe.RecevoirLettre(l);
                    }
                }

                // A_W_T: Si toutes les lettres sont traitées et le traîneau a des lettres mais n'est pas plein,
                // faire partir le traîneau même s'il n'est pas plein
                if (!elfe.Traineau.EnVoyage && elfe.Traineau.Lettres.Count > 0)
                {
                    // Vérifier s'il n'y a plus de lettres en attente de traitement
                    // (sans vérifier les traîneaux car on veut les faire partir)
                    bool plusDeLettresEnAttente = (BureauPereNoel.Count == 0 && FileAttenteFabrication.Count == 0 && FileAttenteEmballage.Count == 0 && FilesAttenteContinents[(int)elfe.Continent].Count == 0);

                    // Vérifier qu'aucun lutin est ou travail
                    bool personneNeTravaille = true;
                    Node<Lutin>? checkLutin = Lutins.Head();
                    while (checkLutin != null && personneNeTravaille)
                    {
                        if (checkLutin.Valeur.Statut == StatutEmploye.EnTravail)
                            personneNeTravaille = false;
                        checkLutin = checkLutin.Next;
                    }

                    //Verifier qu'aucune Nanin est ou Travail
                    Node<Nain>? checkNain = Nains.Head();
                    while (checkNain != null && personneNeTravaille)
                    {
                        if (checkNain.Valeur.Statut == StatutEmploye.EnTravail)
                            personneNeTravaille = false;
                        checkNain = checkNain.Next;
                    }

                    // Si il y a plus de lettres en attente et personne travaille pas, faire partir le traîneau en voyage
                    if (plusDeLettresEnAttente && personneNeTravaille)
                    {
                        elfe.Traineau.PartirEnVoyage();
                    }
                }

                // A_W_T: Avancer le voyage (Une heure)
                MyList<Lettre>? livrees = elfe.Traineau.AvancerVoyage();
                if (livrees != null && livrees.Count > 0)
                {
                    Entrepots[(int)elfe.Continent].AjouterLettres(livrees);
                }

                currentElfeTravail = currentElfeTravail.Next;
            }

            // A_W_T: Calculer coût horaire
            double coutHeure = 0;
            // Lutins
            Node<Lutin>? currentLutin = Lutins.Head();
            while (currentLutin != null)
            {
                Lutin lutin = currentLutin.Valeur;
                if (lutin.Statut == StatutEmploye.EnTravail)
                {
                    coutHeure += 1.5;
                }
                else if (lutin.Statut == StatutEmploye.EnAttente)
                {
                    coutHeure += 1;
                }
                // else coutHeure += 0; 

                currentLutin = currentLutin.Next;
            }

            // Nains
            Node<Nain>? currentNain = Nains.Head();
            while (currentNain != null)
            {
                Nain nain = currentNain.Valeur;
                if (nain.Statut == StatutEmploye.EnTravail)
                {
                    coutHeure += 1;
                }
                else if (nain.Statut == StatutEmploye.EnAttente)
                {
                    coutHeure += 0.5;
                }

                currentNain = currentNain.Next;
            }

            // Elfes
            Node<Elfe>? currentElfe = Elfes.Head();
            while (currentElfe != null)
            {
                Elfe elfe = currentElfe.Valeur;
                if (elfe.Traineau.EnVoyage)
                {
                    coutHeure += 2;
                }
                else if (elfe.Traineau.Lettres.Count > 0)
                {
                    coutHeure += 1.5;
                }

                currentElfe = currentElfe.Next;
            }

            // A_W_T: Ajouter le coût de cette heure dans la liste des coûts horaires
            CoutsParHeure.AddLast(coutHeure);
            // A_W_T: Ajouter le coût de cette heure au coût total depuis le début de la simulation
            CoutTotal += coutHeure;
        }

        //Variable pour verifier si il y a des 
        public bool ToutesLettresTraitees()
        {
            if (BureauPereNoel.Count > 0) return false;
            if (FileAttenteFabrication.Count > 0) return false;
            if (FileAttenteEmballage.Count > 0) return false;

            // Vérifier si des lutins travaillent
            /* Code précédent: 
            foreach (Lutin lutin in Lutins)
            {
                if (lutin.Statut == StatutEmploye.EnTravail)
                    return false;
            }

            // Vérifier si des nains travaillent
            foreach (Nain nain in Nains)
            {
                if (nain.Statut == StatutEmploye.EnTravail)
                    return false;
            }

            // Vérifier les files d'attente des continents
            foreach (MyQueue<Lettre> file in FilesAttenteContinents)
            {
                if (file.Count > 0)
                    return false;
            }

            // Vérifier les elfes et traîneaux
            foreach (Elfe elfe in Elfes)
            {
                if (elfe.Traineau.EnVoyage || elfe.Traineau.Lettres.Count > 0)
                    return false;
            }
            */

            // Vérifier si des lutins travaillent

            Node<Lutin>? currentLutin = Lutins.Head();
            while (currentLutin != null)
            {
                if (currentLutin.Valeur.Statut == StatutEmploye.EnTravail)
                    return false;
                currentLutin = currentLutin.Next;
            }

            // Vérifier si des nains travaillent
            Node<Nain>? currentNain = Nains.Head();
            while (currentNain != null)
            {
                if (currentNain.Valeur.Statut == StatutEmploye.EnTravail)
                    return false;
                currentNain = currentNain.Next;
            }

            // Vérifier les files d'attente des continents
            for (int i = 0; i < FilesAttenteContinents.Length; i++)
            {
                MyQueue<Lettre> file = FilesAttenteContinents[i];
                if (file.Count > 0)
                    return false;
            }

            // Vérifier les elfes et traîneaux
            Node<Elfe>? currentElfe = Elfes.Head();
            while (currentElfe != null)
            {
                Elfe elfe = currentElfe.Valeur;
                if (elfe.Traineau.EnVoyage || elfe.Traineau.Lettres.Count > 0)
                    return false;
                currentElfe = currentElfe.Next;
            }
            return true;
        }

        public void AvancerJusquaJourSuivant()
        {
            // A REMPLIR
            // A_W_T: Calculer le nombre d'heures restantes jusqu'à la fin de la journée de 12h
            int heuresRestantes = 12 - (HeureActuelle % 12);

            // A_W_T: Avancer d'une heure à la fois jusqu'à la fin de la journée
            for (int i = 0; i < heuresRestantes; i++)
                AvancerUneHeure();
        }

        public void ModifierNombreLutins(int nouveauNombre)
        {
            // Cette Méthode est à écrire.
            // A_W_T: Vérifier que le nombre de lutins est valide (>=0 et <= nbLutins maximum)
            if (nouveauNombre < 0)
            {
                Console.WriteLine("❌ Nombre invalide (minimum: 0)");
                Console.ReadKey();
                return;
            }

            if (nouveauNombre > NbLutins)
            {
                Console.WriteLine($"❌ Nombre invalide (maximum: {NbLutins})");
                Console.ReadKey();
                return;
            }

            // A_W_T: Compter les lutins actuellement en repos
            int lutinsEnRepos = 0;
            Node<Lutin>? currentLutin = Lutins.Head();
            while (currentLutin != null)
            {
                if (currentLutin.Valeur.Statut == StatutEmploye.EnRepos)
                    lutinsEnRepos++;
                currentLutin = currentLutin.Next;
            }

            // A_W_T: Calculer combien de lutins on veut activer
            int lutinsActifsActuels = Lutins.Count - lutinsEnRepos;

            // A_W_T: Si on veut rappeler des lutins en repos, vérifier le délai de 12h
            if (HeureActuelle - DerniereModificationLutins < 12)
            {
                Console.WriteLine("❌ Impossible: délai de 12 heures non respecté pour rappeler des lutins");
                Console.WriteLine($"Heures restantes: {12 - (HeureActuelle - DerniereModificationLutins)}");
                Console.ReadKey();
                return;
            }

            // A_W_T: Mettre en repos les lutins excédentaires
            if (nouveauNombre < lutinsActifsActuels)
            {
                int aMettreRepos = lutinsActifsActuels - nouveauNombre;
                currentLutin = Lutins.Head();
                while (currentLutin != null && aMettreRepos > 0)
                {
                    Lutin lutin = currentLutin.Valeur;
                    if (lutin.Statut == StatutEmploye.EnAttente)
                    {
                        lutin.Statut = StatutEmploye.EnRepos;
                        aMettreRepos--;
                    }
                    currentLutin = currentLutin.Next;
                }
            }
            // A_W_T: Rappeler des lutins en repos
            else if (nouveauNombre > lutinsActifsActuels)
            {
                int aRappeler = nouveauNombre - lutinsActifsActuels;
                currentLutin = Lutins.Head();
                while (currentLutin != null && aRappeler > 0)
                {
                    Lutin lutin = currentLutin.Valeur;
                    if (lutin.Statut == StatutEmploye.EnRepos)
                    {
                        lutin.Statut = StatutEmploye.EnAttente;
                        aRappeler--;
                    }
                    currentLutin = currentLutin.Next;
                }
            }

            // A_W_T: Mettre à jour l'heure de la dernière modification seulement si on a modifié
            if ((nouveauNombre - lutinsActifsActuels) != 0)
            {
                DerniereModificationLutins = HeureActuelle;
            }
            Console.WriteLine($"✅ Lutins actifs modifiés à: {nouveauNombre}");
            Console.ReadKey();
        }
        public void ModifierNombreNains(int nouveauNombre)
        {
            // Cette Méthode est à écrire.
            // A_W_T: Vérifier que le nombre de nains est valide (>=0 et <= nbNains maximum)
            if (nouveauNombre < 0)
            {
                Console.WriteLine("❌ Nombre invalide (minimum: 0)");
                Console.ReadKey();
                return;
            }

            if (nouveauNombre > NbNains)
            {
                Console.WriteLine($"❌ Nombre invalide (maximum: {NbNains})");
                Console.ReadKey();
                return;
            }

            // A_W_T: Compter les nains actuellement en repos
            int nainsEnRepos = 0;
            Node<Nain>? currentNain = Nains.Head();
            while (currentNain != null)
            {
                if (currentNain.Valeur.Statut == StatutEmploye.EnRepos)
                    nainsEnRepos++;
                currentNain = currentNain.Next;
            }

            // A_W_T: Calculer combien de nains on veut activer
            int nainsActifsActuels = Nains.Count - nainsEnRepos;

            // A_W_T: Si on veut rappeler des nains en repos, vérifier le délai de 24h
            if (HeureActuelle - DerniereModificationNains < 24)
            {
                Console.WriteLine("❌ Impossible: délai de 24 heures non respecté pour rappeler des nains");
                Console.WriteLine($"Heures restantes: {24 - (HeureActuelle - DerniereModificationNains)}");
                Console.ReadKey();
                return;
            }

            // A_W_T: Mettre en repos les nains excédentaires
            if (nouveauNombre < nainsActifsActuels)
            {
                int aMettreRepos = nainsActifsActuels - nouveauNombre;
                currentNain = Nains.Head();
                while (currentNain != null && aMettreRepos > 0)
                {
                    Nain nain = currentNain.Valeur;
                    if (nain.Statut == StatutEmploye.EnAttente)
                    {
                        nain.Statut = StatutEmploye.EnRepos;
                        aMettreRepos--;
                    }
                    currentNain = currentNain.Next;
                }
            }
            // A_W_T: Rappeler des nains en repos
            else if (nouveauNombre > nainsActifsActuels)
            {
                int aRappeler = nouveauNombre - nainsActifsActuels;
                currentNain = Nains.Head();
                while (currentNain != null && aRappeler > 0)
                {
                    Nain nain = currentNain.Valeur;
                    if (nain.Statut == StatutEmploye.EnRepos)
                    {
                        nain.Statut = StatutEmploye.EnAttente;
                        aRappeler--;
                    }
                    currentNain = currentNain.Next;
                }
            }

            // A_W_T: Mettre à jour l'heure de la dernière modification seulement si on a modifié
            if ((nouveauNombre - nainsActifsActuels) != 0)
            {
                DerniereModificationNains = HeureActuelle;
            }

            Console.WriteLine($"✅ Nains actifs modifiés à: {nouveauNombre}");
            Console.ReadKey();
        }
        public void AfficherIndicateurs()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║  INDICATEURS - Jour {JourActuel}, Heure {HeureActuelle % 12 + 1}/12");
            Console.WriteLine("╠════════════════════════════════════════════════════════════╣");

            // Lutins - compter manuellement
            int lutinsEnTravail = 0;
            int lutinsEnAttente = 0;
            int lutinsEnRepos = 0;
            /* Code précédent: 
            foreach (Lutin lutin in Lutins)
            {
                if (lutin.Statut == StatutEmploye.EnTravail)
                    lutinsEnTravail++;
                else if (lutin.Statut == StatutEmploye.EnAttente)
                    lutinsEnAttente++;
                else if (lutin.Statut == StatutEmploye.EnRepos)
                    lutinsEnRepos++;
            }
            */

            Node<Lutin>? currentLutin = Lutins.Head();
            while (currentLutin != null)
            {
                Lutin lutin = currentLutin.Valeur;

                if (lutin.Statut == StatutEmploye.EnTravail)
                    lutinsEnTravail++;
                else if (lutin.Statut == StatutEmploye.EnAttente)
                    lutinsEnAttente++;
                else if (lutin.Statut == StatutEmploye.EnRepos)
                    lutinsEnRepos++;

                currentLutin = currentLutin.Next;
            }

            Console.WriteLine("║ LUTINS:");
            Console.WriteLine($"║   • En travail: {lutinsEnTravail}");
            Console.WriteLine($"║   • En attente: {lutinsEnAttente}");
            Console.WriteLine($"║   • En repos: {lutinsEnRepos}");
            Console.WriteLine($"║   • Cadeaux en fabrication: {lutinsEnTravail}");
            Console.WriteLine($"║   • Lettres en attente: {FileAttenteFabrication.Count}");

            // Nains - compter manuellement
            int nainsEnTravail = 0;
            int nainsEnAttente = 0;
            int nainsEnRepos = 0;
            /* Code précédent: 
            foreach (Nain nain in Nains)
            {
                if (nain.Statut == StatutEmploye.EnTravail)
                    nainsEnTravail++;
                else if (nain.Statut == StatutEmploye.EnAttente)
                    nainsEnAttente++;
                else if (nain.Statut == StatutEmploye.EnRepos)
                    nainsEnRepos++;
            }
            */

            Node<Nain>? currentNain = Nains.Head();
            while (currentNain != null)
            {
                Nain nain = currentNain.Valeur;

                if (nain.Statut == StatutEmploye.EnTravail)
                    nainsEnTravail++;
                else if (nain.Statut == StatutEmploye.EnAttente)
                    nainsEnAttente++;
                else if (nain.Statut == StatutEmploye.EnRepos)
                    nainsEnRepos++;

                currentNain = currentNain.Next;
            }

            Console.WriteLine("║ NAINS:");
            Console.WriteLine($"║   • En travail: {nainsEnTravail}");
            Console.WriteLine($"║   • En attente: {nainsEnAttente}");
            Console.WriteLine($"║   • En repos: {nainsEnRepos}");
            Console.WriteLine($"║   • Cadeaux en emballage: {nainsEnTravail}");
            Console.WriteLine($"║   • Cadeaux en attente d'emballage: {FileAttenteEmballage.Count}");

            // Elfes et traîneaux
            Console.WriteLine("║ ELFES ET TRAÎNEAUX:");
            /* Code précédent: 
            foreach (Elfe elfe in Elfes)
            {
                string statut = elfe.Traineau.EnVoyage ?
                    $"En voyage ({elfe.Traineau.HeuresVoyageRestantes}h restantes)" :
                    $"Au chargement ({elfe.Traineau.Lettres.Count}/{NbJouetParTraineau})";
                int enAttente = FilesAttenteContinents[(int)elfe.Continent].Count;
                Console.WriteLine($"║   • {elfe.Continent}: {statut}, En attente: {enAttente}");
            }
            */

            Node<Elfe>? currentElfe = Elfes.Head();
            while (currentElfe != null)
            {
                Elfe elfe = currentElfe.Valeur;

                string statut = elfe.Traineau.EnVoyage ?
                    $"En voyage ({elfe.Traineau.HeuresVoyageRestantes}h restantes)" :
                    $"Au chargement ({elfe.Traineau.Lettres.Count}/{NbJouetParTraineau})";

                int enAttente = FilesAttenteContinents[(int)elfe.Continent].Count;

                Console.WriteLine($"║   • {elfe.Continent}: {statut}, En attente: {enAttente}");

                currentElfe = currentElfe.Next;
            }

            // Coûts - calculer la moyenne manuellement
            Console.WriteLine("║ COÛTS:");
            Console.WriteLine($"║   • Coût total: {CoutTotal:F2} pièces d'or");

            double coutMoyen = 0;
            if (CoutsParHeure.Count > 0)
            {
                double somme = 0;
                /* Code précédent: 
                foreach (double cout in CoutsParHeure)
                {
                    somme += cout;
                }
                */

                Node<double>? current = CoutsParHeure.Head();
                while (current != null)
                {
                    somme += current.Valeur;
                    current = current.Next;
                }
                coutMoyen = somme / CoutsParHeure.Count;
            }
            Console.WriteLine($"║   • Coût moyen/heure: {coutMoyen:F2} pièces d'or");

            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");
        }

        public void AfficherBilan()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                     BILAN FINAL");
            Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║ Durée totale: {JourActuel - 1} jours et {HeureActuelle % 12} heures");
            Console.WriteLine($"║ Coût total: {CoutTotal:F2} pièces d'or");

            // Calculer la moyenne manuellement
            double coutMoyen = 0;
            if (CoutsParHeure.Count > 0)
            {
                double somme = 0;
                /* Code précédent: 
                foreach (double cout in CoutsParHeure)
                {
                    somme += cout;
                }
                */

                Node<double>? current = CoutsParHeure.Head();
                while (current != null)
                {
                    somme += current.Valeur;
                    current = current.Next;
                }
                coutMoyen = somme / CoutsParHeure.Count;
            }
            Console.WriteLine($"║ Coût moyen par heure: {coutMoyen:F2} pièces d'or");

            Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ ENTREPÔTS CONTINENTAUX:");

            for (int i = 0; i < Entrepots.Length; i++)
            {
                Entrepot entrepot = Entrepots[i];
                Console.WriteLine($"║ {entrepot.Continent}:");
                Console.WriteLine($"║   Total: {entrepot.Lettres.Count} jouets");
                int[] stats = entrepot.GetStatistiques();

                // Parcourir chaque type de cadeau
                for (int j = 0; j < stats.Length; j++)
                {
                    if (stats[j] > 0)
                    {
                        TypeCadeau type = (TypeCadeau)j;
                        Console.WriteLine($"║   • {type}: {stats[j]}");
                    }
                }
            }

            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");
        }
    }

    // ============= PROGRAMME PRINCIPAL =============

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Simulation simulation = null;
            bool continuer = true;

            while (continuer)
            {
                if (simulation == null)
                {
                    simulation = MenuInitialisation();
                }
                else
                {
                    continuer = MenuPrincipal(simulation);

                    if (continuer && simulation.ToutesLettresTraitees())
                    {
                        Console.WriteLine("\n🎄 Toutes les lettres ont été traitées! 🎄");
                        simulation.AfficherBilan();

                        Console.Write("\nVoulez-vous lancer une nouvelle simulation? (o/n): ");
                        string choix = Console.ReadLine().ToLower();
                        if (choix == "o" || choix == "oui")
                        {
                            simulation = null;
                        }
                        else
                        {
                            continuer = false;
                        }
                    }
                }
            }

            Console.WriteLine("\n🎅 Joyeux Noël! 🎄");
        }

        static Simulation MenuInitialisation()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║          BIENVENUE AU PAYS DU PÈRE NOËL                    ║");
            Console.WriteLine("║              Initialisation de la simulation               ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            //J'ai ajouté de verification pour entre sur que l'entre est un entier sinon on recommence 
            Console.Write("Nombre de lutins disponibles: ");
            string a = Console.ReadLine();
            bool IsValidLutins = int.TryParse(a, out int nbLutins);
            if (!IsValidLutins)
            {
                Console.WriteLine("❌ Choix invalide.");
                Console.WriteLine("Appuyez sur une touche pour recommencer...");
                Console.ReadLine();
                MenuInitialisation();
            }

            Console.Write("Nombre de nains disponibles: ");
            string b = Console.ReadLine();
            bool IsValidNains = int.TryParse(b, out int nbNains);
            if (!IsValidNains)
            {
                Console.WriteLine("❌ Choix invalide.");
                Console.WriteLine("Appuyez sur une touche pour recommencer...");
                Console.ReadLine();
                MenuInitialisation();
            }

            Console.Write("Nombre d'enfants: ");
            string c = Console.ReadLine();
            bool IsValidEnfants = int.TryParse(c, out int nbEnfants);
            if (!IsValidEnfants)
            {
                Console.WriteLine("❌ Choix invalide.");
                Console.WriteLine("Appuyez sur une touche pour recommencer...");
                Console.ReadLine();
                MenuInitialisation();
            }

            Console.Write("Nombre maximum de lettres par heure: ");
            string d = Console.ReadLine();
            bool IsValidLettres = int.TryParse(d, out int nbLettresParHeure);
            if (!IsValidLettres)
            {
                Console.WriteLine("❌ Choix invalide.");
                Console.WriteLine("Appuyez sur une touche pour recommencer...");
                Console.ReadLine();
                MenuInitialisation();
            }

            Console.Write("Capacité de chaque traîneau: ");
            string e = Console.ReadLine();
            bool IsValidTraineau = int.TryParse(e, out int nbJouetParTraineau);
            if (!IsValidTraineau)
            {
                Console.WriteLine("❌ Choix invalide.");
                Console.WriteLine("Appuyez sur une touche pour recommencer...");
                Console.ReadLine();
                MenuInitialisation();
            }

            Console.WriteLine("\n✅ Simulation initialisée avec succès!");
            Console.WriteLine("Appuyez sur une touche pour continuer...");
            Console.ReadKey();

            return new Simulation(nbLutins, nbNains, nbEnfants, nbLettresParHeure, nbJouetParTraineau);
        }

        static bool MenuPrincipal(Simulation simulation)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                 GESTION DU PÈRE NOËL                       ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ 1. Avancer d'une heure                                     ║");
            Console.WriteLine("║ 2. Avancer jusqu'au début de la journée suivante           ║");
            Console.WriteLine("║ 3. Afficher les indicateurs                                ║");
            Console.WriteLine("║ 4. Gérer les lutins                                        ║");
            Console.WriteLine("║ 5. Gérer les nains                                         ║");
            Console.WriteLine("║ 6. Visualiser les entrepôts                                ║");
            Console.WriteLine("║ 7. Afficher le bilan et continuer                          ║");
            Console.WriteLine("║ 8. Afficher le bilan et arrêter                            ║");
            Console.WriteLine("║ 9. Afficher le bilan et relancer                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
            Console.Write("\nVotre choix: ");

            string choix = Console.ReadLine();

            switch (choix)
            {
                case "1":
                    simulation.AvancerUneHeure();   // Cette Méthode est à écrire.
                    Console.WriteLine($"\n✅ Avancé à: Jour {simulation.JourActuel}, Heure {simulation.HeureActuelle % 12 + 1}");
                    Console.WriteLine("Appuyez sur une touche pour continuer...");
                    Console.ReadKey();
                    return true;

                case "2":
                    int heuresAvant = simulation.HeureActuelle;
                    simulation.AvancerJusquaJourSuivant();  // Cette Méthode est à écrire.
                    Console.WriteLine($"\n✅ Avancé jusqu'à: Jour {simulation.JourActuel}, Heure 1");
                    Console.WriteLine($"   ({simulation.HeureActuelle - heuresAvant} heures écoulées)");
                    Console.WriteLine("Appuyez sur une touche pour continuer...");
                    Console.ReadKey();
                    return true;

                case "3":
                    simulation.AfficherIndicateurs();
                    Console.WriteLine("Appuyez sur une touche pour continuer...");
                    Console.ReadKey();
                    return true;

                case "4":
                    MenuGestionLutins(simulation);
                    return true;

                case "5":
                    MenuGestionNains(simulation);
                    return true;

                case "6":
                    AfficherEntrepots(simulation);
                    Console.WriteLine("Appuyez sur une touche pour continuer...");
                    Console.ReadKey();
                    return true;

                case "7":
                    simulation.AfficherBilan();
                    Console.WriteLine("Appuyez sur une touche pour continuer...");
                    Console.ReadKey();
                    return true;

                case "8":
                    simulation.AfficherBilan();
                    return false;

                case "9":
                    simulation.AfficherBilan();
                    Console.WriteLine("\n🔄 Redémarrage de la simulation...");
                    Console.WriteLine("Appuyez sur une touche pour continuer...");
                    Console.ReadKey();
                    return false;

                default:
                    Console.WriteLine("❌ Choix invalide.");
                    Console.WriteLine("Appuyez sur une touche pour continuer...");
                    Console.ReadKey();
                    return true;
            }
        }
        static void MenuGestionLutins(Simulation simulation)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                   GESTION DES LUTINS                       ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            // Compter les lutins actifs
            int actifs = 0;
            /* Code précédent: 
            foreach (Lutin lutin in simulation.Lutins)
            {
                if (lutin.Statut != StatutEmploye.EnRepos)
                    actifs++;
            }
            */
            Node<Lutin>? currentLutin = simulation.Lutins.Head();
            while (currentLutin != null)
            {
                Lutin lutin = currentLutin.Valeur;

                if (lutin.Statut != StatutEmploye.EnRepos)
                    actifs++;

                currentLutin = currentLutin.Next;
            }

            Console.WriteLine($"Lutins actuellement actifs: {actifs}/{simulation.NbLutins}");
            Console.WriteLine($"Dernière modification: il y a {simulation.HeureActuelle - simulation.DerniereModificationLutins} heures");
            Console.WriteLine($"(Modification possible après 12 heures)\n");

            Console.Write("Nouveau nombre de lutins actifs (ou 'c' pour annuler): ");
            string input = Console.ReadLine();

            if (input.ToLower() != "c")
            {
                if (int.TryParse(input, out int nouveau))
                {
                    simulation.ModifierNombreLutins(nouveau);   // Cette Méthode est à écrire.
                }
                else
                {
                    Console.WriteLine("❌ Nombre invalide.");
                }
            }

            Console.WriteLine("\nAppuyez sur une touche pour continuer...");
            Console.ReadKey();
        }

        static void MenuGestionNains(Simulation simulation)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                   GESTION DES NAINS                        ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            // Compter les nains actifs
            int actifs = 0;
            /* Code précédent: 
            foreach (Nain nain in simulation.Nains)
            {
                if (nain.Statut != StatutEmploye.EnRepos)
                    actifs++;
            }
            */

            Node<Nain>? currentNain = simulation.Nains.Head();
            while (currentNain != null)
            {
                Nain nain = currentNain.Valeur;

                if (nain.Statut != StatutEmploye.EnRepos)
                    actifs++;

                currentNain = currentNain.Next;
            }

            Console.WriteLine($"Nains actuellement actifs: {actifs}/{simulation.NbNains}");
            Console.WriteLine($"Dernière modification: il y a {simulation.HeureActuelle - simulation.DerniereModificationNains} heures");

            Console.WriteLine($"(Modification possible après 24 heures)\n");

            Console.Write("Nouveau nombre de nains actifs (ou 'c' pour annuler): ");
            string input = Console.ReadLine();

            if (input.ToLower() != "c")
            {
                if (int.TryParse(input, out int nouveau))
                {
                    simulation.ModifierNombreNains(nouveau);    // Cette Méthode est à écrire.
                }
                else
                {
                    Console.WriteLine("❌ Nombre invalide.");
                }
            }

            Console.WriteLine("\nAppuyez sur une touche pour continuer...");
            Console.ReadKey();
            //Tien ajouter     return; 
        }

        static void AfficherEntrepots(Simulation simulation)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              ÉTAT DES ENTREPÔTS CONTINENTAUX               ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            for (int i = 0; i < simulation.Entrepots.Length; i++)
            {
                Entrepot entrepot = simulation.Entrepots[i];
                Console.WriteLine($"═══ {entrepot.Continent} ═══");
                Console.WriteLine($"Total de jouets stockés: {entrepot.Lettres.Count}");

                int[] stats = entrepot.GetStatistiques();
                Console.WriteLine("Répartition par catégorie d'âge:");

                // Parcourir les types de cadeaux dans l'ordre de l'enum
                foreach (TypeCadeau type in Enum.GetValues(typeof(TypeCadeau)))
                {
                    int index = (int)type;
                    if (stats[index] > 0)
                    {
                        string categorie;
                        switch (type)
                        {
                            case TypeCadeau.Nounours:
                                categorie = "0-2 ans (Nounours)";
                                break;
                            case TypeCadeau.Tricycle:
                                categorie = "3-5 ans (Tricycle)";
                                break;
                            case TypeCadeau.Jumelles:
                                categorie = "6-10 ans (Jumelles)";
                                break;
                            case TypeCadeau.AbonnementGeekyJunior:
                                categorie = "11-15 ans (Abonnement)";
                                break;
                            case TypeCadeau.Ordinateur:
                                categorie = "16-18 ans (Ordinateur)";
                                break;
                            default:
                                categorie = "Inconnu";
                                break;
                        }
                        Console.WriteLine($"  • {categorie}: {stats[index]}");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}