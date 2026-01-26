# Base de confiture

Template de projet Unity pour démarrer les games jam avec certaines fonctionnalités basiques déjà implémentés et l'organisation des dossiers du projets.

## Features
- [X] Un game manager permettant de gérer le passage des niveaux 
- [X] Des animations de transitions entre les scènes avec un scene manager
- [ ] Un audio Manager[TODO]
- [ ] Une architecture de projet déjà préparée avec des dossiers
- [ ] Une scène par défaut avec une organisation déjà faite des game object.
- [ ] Un système de feedback simple avec quelques feedbacks déjà implémentés

## Guide d'utilisation

Répertoire à cloner puis fork pour démarrer un nouveau projet de jam

Des exemples d'utilisations sont présents dans les scènes samples.

## Architecture

## Scenes

**Pour créer une nouvelle scene** : faire Ctrl+N ou dans "Fichiers\Nouvelle scene" et sélectionner le template "Base Scene". Sert pour avoir une seule scene a modifier en cas de modif globale.


Le prefab à la base de chaque scène *BaseDeConfiote* à la base de chaque scène contient les games objects suivant. 
- **PERSISTENT DATA** : Contient tous les objets qui doivent être présents sur TOUTES les scènes  **Ne pas modifier directement dans la scène** il faut modifier le prefab directement pour que les changements soient appliqués à toute les scènes:
    - Camera
    - Event System
    - Certains managers : 
        - game manager
        - Scene Manager
        - audio manager.
       
- **SCENE SPECIFIC** Contient tous les objets relatif a la scène. 



## Feedback 

Les feedbacks sont des monobehaviour permettent d'implémenter rapidement des effets visuels uniquement via l'inspecteur sans code nécessaire. Les feedbacks n'ont pas pour vocation de gérer la logique du jeu mais permettent un retour visuel implémentable sans code et facilement testable.

On peut tester les feedbacks en mode play en cliquant sur le composant sur le menu contextuel "..." -> "Test feedback"

Pour appeler plusieurs feedbacks en même temps on peut utiliser un FeedbackPlayer qui va executer tous les feedbacks attaché au gameobject. 
Ex :en cas de blessure le personnage qui devient rouge + un son
On va créer un gameobject vide sous le joueur 
- Player
    - FB_Degat <- mettre le FeedBackPlayer ici 
        -FB_ChangeColour
        -FB_PlaySond 

Voir exemple dans la scene template 1.




## Scripts 

### Singleton
Tous les managers sont des singletons. Tous les singletons héritent de la classe abstraite *Singleton*. 

### Appeler une fonction avec un délai

Pour appeler une fonction après un temps fixe on peut utiliser. 

Delayer.DelayThenCall(this, 2f, () => Debug.Log("Ceci s'affiche après 2 secondes !"));

### Valeur observable
  

### Bonnes pratiques 
Ne pas mettre tous les composants sur le même game object. Exemple : mettre le sprite sur un game object enfant appelé "model" permet plus de liberté. Attention en déplaçant les games objects à bien prendre le game object parent et pas juste le model.



### Oupsi  
En cas de crash à l'ouverture erreur "Resizing lmdb map failed". Supprimer le dossier Library et relancer le projet
[TODO] voir à quoi c'est dû
