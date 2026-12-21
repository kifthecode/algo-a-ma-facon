class Program
{
    // Recherche binaire : trouve la position (l'index) d'une valeur dans une liste TRIÉE.
    // Retourne DEUX choses grâce à un tuple :
    //   - index  : la position trouvée, ou null si la valeur n'existe pas
    //   - essais : le nombre de fois où on a regardé un élément du milieu
    // Le type "int?" veut dire "un entier OU null".
    static (int? index, int essais) BinarySearch(List<int> list, int item)
    {
        // "low" = début de la zone où on cherche (index du premier élément)
        int low = 0;

        // "high" = fin de la zone où on cherche (index du dernier élément)
        // Count donne le nombre d'éléments, mais les index commencent à 0,
        // donc le dernier index est Count - 1.
        int high = list.Count - 1;

        // Compteur d'essais : il démarre à 0 et augmente de 1 à chaque tour de boucle.
        int essais = 0;

        // Tant qu'il reste une zone à explorer (low ne dépasse pas high), on continue.
        // Si low > high, la zone est vide : la valeur n'est pas dans la liste.
        while (low <= high)
        {
            // Chaque tour de boucle = 1 essai (on regarde 1 élément de la liste)
            essais++;

            // On regarde l'élément au MILIEU de la zone actuelle.
            // (division entière : 7 / 2 = 3, pas 3.5)
            int mid = (low + high) / 2;

            // "guess" = la valeur qui se trouve à cet index du milieu
            int guess = list[mid];

            // Cas 1 : on est tombé pile sur la valeur cherchée
            // -> on renvoie son index ET le nombre d'essais
            if (guess == item)
            {
                return (mid, essais);
            }

            // Cas 2 : la valeur du milieu est TROP GRANDE.
            // Comme la liste est triée, la valeur cherchée est forcément à gauche.
            // On garde donc seulement la moitié gauche : le nouveau "high" est juste avant mid.
            // (le -1 est important : mid a déjà été testé, inutile de le regarder encore)
            if (guess > item)
            {
                high = mid - 1;
            }
            // Cas 3 : la valeur du milieu est TROP PETITE.
            // La valeur cherchée est forcément à droite.
            // On garde donc seulement la moitié droite : le nouveau "low" est juste après mid.
            else
            {
                low = mid + 1;
            }
            // À chaque tour, on élimine la moitié des éléments restants.
            // Pour 256 éléments, 9 tours maximum suffisent (2^8 = 256, +1 pour le dernier essai).
        }

        // On sort de la boucle sans avoir trouvé la valeur : elle n'est pas dans la liste.
        // On renvoie null pour l'index, mais on renvoie quand même le nombre d'essais faits.
        return (null, essais);
    }

    // Petite méthode pour ne pas répéter le même code à chaque test.
    static void Tester(List<int> list, int valeur)
    {
        // On récupère les deux valeurs renvoyées par BinarySearch
        var (index, essais) = BinarySearch(list, valeur);

        if (index == null)
        {
            Console.WriteLine($"Recherche de {valeur} : None (pas trouvé après {essais} essai(s))");
        }
        else
        {
            Console.WriteLine($"Recherche de {valeur} : index {index} (trouvé en {essais} essai(s))");
        }
    }

    static void Main()
    {
        // Crée une liste triée de 1 à 256 (indispensable pour la recherche binaire)
        List<int> myList = Enumerable.Range(1, 256).ToList();

        // 3 est à l'index 2 (1 -> index 0, 2 -> index 1, 3 -> index 2)
        Tester(myList, 3);     // => index 2, 8 essais

        // -1 n'existe pas dans la liste
        Tester(myList, -1);    // => None, 8 essais

        // 1 est le tout premier élément (index 0)
        Tester(myList, 1);     // => index 0, 8 essais

        // 256 est le tout dernier élément (index 255)
        Tester(myList, 256);   // => index 255, 9 essais

        // 128 est l'élément du milieu (index 127) : trouvé dès le 1er essai
        Tester(myList, 128);   // => index 127, 1 essai

        // 257 dépasse le dernier élément, il n'existe pas
        Tester(myList, 257);   // => None, 9 essais
    }
}