# Base de confiture
 Creation 07/06/2025


Projet Unity vierge pour démarrer les games jam avec une architecture de projets et les fonctionnalités basiques déjà implémentés.

## Features
- [ ] Un game manager permettant de gérer le passage des niveaux 
- [ ] Des transitions entre les scènes avec un scene manager
- [ ] Un audio Manager pour faire [TODO]
- [ ] Une architecture de projet déjà préparée avec des dossiers
- [ ] Une scène par défaut avec une organisation déjà faite.
- [ ] Un système de feedback simple avec quelques feedbacks déjà implémentés    [TODO]

## Guide d'utilisation



## Architecture

## Scenes

**Créer une nouvelle scene** : faire Ctrl+N ou dans "Fichiers\Nouvelle scene" et sélectionner le template "Base Scene". Sert pour avoir une seule scene a modifier en cas de modif globale.

Ajouter au build. [TODO] Ajouter méthode pour le faire ?

Le prefab à la base *BaseDeConfiote* contient les dossiers suivant. 
- PERSISTENT DATA : Contient le game manager, audio manager. **Ne pas modifier directement dans la scène** il faut modifier le prefab directement pour que les changements soient appliqués à toute les scènes
- MANAGERS : Contiens les managers spécifiques à la scène

Comment utiliser : 

Pour les modifs pour toutes les scènes il faut 



## Scripts 

### Singleton
Tous les managers sont des singletons. Tous les singletons héritent de la classe abstraite *Singleton*. 

Exemple de code

### Appeler une fonction avec un délai

Pour appeler une fonction après un temps fixe on peut utiliser. 

Delayer.DelayThenCall(this, 2f, () => Debug.Log("Ceci s'affiche après 2 secondes !"));




