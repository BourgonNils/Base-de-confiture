# Base de confiture

Template de projet Unity pour démarrer les games jam avec certaines fonctionnalités basiques déjà implémentés et l'organisation des dossiers du projets.


En cas de crash à l'ouverture erreur (Erreur :"Resizing lmdb map failed"). Supprimer le dossier Library et relancer le projet
[TODO] voir à quoi c'est dû


## Features
- [X] Un scene manager permettant de gérer ls transitions entre les scenes avec des animations 
- [ ] Un audio Manager[TODO]
- [X] Une architecture de projet déjà préparée avec des dossiers
- [X] Une scène par défaut avec une organisation déjà faite des game object.
- [X] Un système de feedback simple avec quelques feedbacks déjà implémentés
- [X] Plusieurs scripts utiles - champ protégé avec un event à chaque modif, possibilité d'appeler les fonctions avec un délai
- [X] Une classe logger et un debugger de collider pour faciliter le debugg 

## Guide d'utilisation

Répertoire à cloner puis fork pour démarrer un nouveau projet de jam

Des exemples d'utilisations sont présents dans les scènes samples.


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

Pour appeler une fonction après un temps fixe on peut utiliser la classe statique delayer. 

Delayer.DelayThenCall(this, 2f, () => Debug.Log("Ceci s'affiche après 2 secondes !"));

### Valeur observable
ObservableField est une classe qui permet d'encapsuler un champ pour pouvoir lancer un évenement à chaque modification de la valeur du champ. (équivalent pattern observer)


Exemple :
Le champ playerHealth qu'on va déclarer ainsi dans la classe player : 

public ObservableField<int> playerHealth = new ObservableField<int>(10);

Dans une autre classe on peut écrire dans le start: 

public void Start()
{
    player.playerHealth.Bind(this,on_player_health_change);
}

on_player_health_change est une fonction. 


Pas besoin de se "désinscrire" lors de la supression/désactivation du listener, tout est géré dans la calsse Observable Field. 

Voir exemple dans les samples : Observer_De_Bol.cs


### Bonnes pratiques 
Ne pas mettre tous les composants sur le même game object. Exemple : mettre le sprite sur un game object enfant appelé "model" permet plus de liberté. Attention en déplaçant les games objects à bien prendre le game object parent et pas juste le model.


