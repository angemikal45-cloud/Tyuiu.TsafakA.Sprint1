Sprint 1 — .NET 8.0

Projets inclus (Console / Lib / Test pour chaque tâche) :
- Task 1, Variant 14 — entrée/sortie console, formule a*b/c + a/(b+c)
- Task 2, Variant 1 — kilomètres en miles (1 mile = 1.609 km), arrondi à 3 décimales
- Task 3, Variant 11 — aire d'un triangle à partir des coordonnées de ses trois sommets
- Task 4, Variant 1 — formule 1/(x+2)^2
- Task 5, Variant 6 — numéro du jour de la semaine pour le k-ième jour, 1er janvier = lundi

Chaque projet Lib référence la DLL officielle tyuiu.cources.programming.interfaces.dll et implémente
l'interface ISprint1Task{n}V{variant} correspondante.

Ouvrir Tyuiu.TsafakA.Sprint1.sln dans Visual Studio 2022 17.8+ avec le SDK .NET 8.
Le fichier global.json fixe la famille .NET 8.

Attention : Visual Studio 2019 / MSBuild 16.11 ne prend pas en charge les projets .NET 8.
Le contrôle Educon de la capture attend explicitement net8.0 ; cibler .NET Framework 4.8 ne satisferait donc pas ce contrôle.
