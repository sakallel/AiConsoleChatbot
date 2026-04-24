# 🧠 Chatbot IA Local en .NET avec Ollama

## 🎯 Objectif

Mettre en place un **chatbot IA en local** avec .NET sans utiliser de clé API, en s’appuyant sur un modèle LLM exécuté en local via Ollama.

---

# 🧱 1. Prérequis

## 🖥️ Environnement

* .NET 8 ou supérieur
* PowerShell / Terminal
* Docker Desktop (recommandé si blocage Windows)

## 📦 Outils nécessaires

* Ollama
* Package NuGet :

  * `OllamaSharp`
  * `Microsoft.Extensions.AI`

---

# ⚙️ 2. Installation Ollama (via Docker)

## 🔹 Lancer Ollama

```bash
docker run -d -p 11434:11434 --name ollama ollama/ollama
```

## 🔹 Télécharger un modèle

```bash
docker exec -it ollama ollama run llama3.2:1b
```

---

# 🔎 3. Vérification

```bash
curl http://localhost:11434/api/tags
```

👉 Résultat attendu : liste des modèles disponibles

---

# 💻 4. Création du projet .NET

```bash
dotnet new console -n LocalChatbot
cd LocalChatbot
```

## Ajouter les dépendances

```bash
dotnet add package OllamaSharp
dotnet add package Microsoft.Extensions.AI
```

---

# 🧪 5. Implémentation du chatbot

## 📄 Program.cs

```csharp
using Microsoft.Extensions.AI;
using OllamaSharp;

Console.WriteLine("=== Chatbot LOCAL ===");

var chatClient = new OllamaApiClient(
    "http://localhost:11434",
    "llama3.2:1b");

while (true)
{
    Console.Write("Tapez votre question : ");
    var input = Console.ReadLine();

    if (input == "exit")
        break;

    var response = await chatClient.GetResponseAsync(input);

    Console.WriteLine($"IA : {response.Text}");
    Console.WriteLine("---------");
}
```

---

# ▶️ 6. Exécution

```bash
dotnet run
```

---

# 🧠 7. Fonctionnement

* Le chatbot envoie la requête à Ollama via HTTP (`localhost:11434`)
* Ollama interroge le modèle LLM (`llama3.2:1b`)
* La réponse est retournée au client .NET

---

# ⚠️ 8. Problèmes fréquents

## ❌ Erreur : connexion refusée

👉 Ollama non démarré

Solution :

```bash
docker start ollama
```

---

## ❌ Erreur 404

👉 Modèle non téléchargé

Solution :

```bash
docker exec -it ollama ollama pull llama3.2:1b
```

---

## ❌ Blocage Windows

👉 SmartScreen / Smart App Control

Solution :

* utiliser Docker
* éviter installation directe .exe

---

# 🚀 9. Améliorations possibles

* Ajouter un historique de conversation (context)
* Implémenter un System Prompt
* Passer en API ASP.NET Core
* Ajouter logging / retry (Polly)
* Intégrer OpenTelemetry (monitoring)

---

# 🏁 Conclusion

Cette approche permet de :

* développer avec de l’IA sans dépendre d’un cloud
* travailler offline
* préparer des cas d’usage avancés (RAG, microservices IA)
