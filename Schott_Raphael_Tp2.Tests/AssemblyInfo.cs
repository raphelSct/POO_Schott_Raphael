// Les tests de SpaceInvaders capturent la sortie de la console (Console.SetOut), qui est partagée par tout le processus :
// on exécute donc les tests l'un après l'autre pour que les messages d'un test ne se mélangent pas à ceux d'un autre.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
