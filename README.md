# 🚴‍♂️ Deliveroo Rider - Prestazione Occasionale

> **Un'applicazione Desktop WPF per il monitoraggio delle sessioni di lavoro, il calcolo automatico dei guadagni netti e l'analisi statistica per i rider Deliveroo con contratto di Prestazione Occasionale.**

Questo strumento è progettato specificamente per semplificare la vita dei rider che operano con ritenuta d'acconto, permettendo di tenere traccia in modo preciso delle proprie sessioni di lavoro. Grazie a un'interfaccia intuitiva e a potenti strumenti di calcolo, l'applicazione non si limita a registrare i guadagni lordi, ma calcola in automatico i guadagni netti, deducendo la ritenuta d'acconto e i costi stimati del carburante.

## ✨ Funzionalità Principali

- **📝 Gestione Sessioni di Lavoro**: Inserisci, modifica ed elimina facilmente le tue sessioni di lavoro giornaliere. Registra data, guadagno lordo, numero di consegne, chilometri percorsi e consumo del veicolo.
- **💰 Calcolo del Netto (Prestazione Occasionale)**: Il sistema calcola automaticamente il guadagno netto applicando la ritenuta d'acconto (20%) prevista per le prestazioni occasionali, e sottraendo i costi stimati del carburante.
- **📊 Statistiche Dettagliate**: Visualizza report completi sulle tue performance. L'app genera statistiche giornaliere, mensili e annuali per aiutarti a comprendere meglio i tuoi trend di guadagno.
- **📈 Grafici Integrati**: Analizza i tuoi dati visivamente grazie all'integrazione con *LiveChartsCore*, che offre grafici chiari e dinamici per il monitoraggio delle entrate e delle consegne nel tempo.
- **🌓 Tema Chiaro/Scuro**: Lavora comodamente in qualsiasi condizione di luce. L'app supporta il cambio rapido tra modalità chiara e scura (Dark Mode), salvando la tua preferenza.
- **🗄️ Database Locale**: Tutti i tuoi dati sono salvati in sicurezza localmente su un database SQLite leggero e veloce, senza necessità di connessioni a server cloud.

## 🛠️ Tecnologie Utilizzate

Questo progetto è stato sviluppato utilizzando moderne tecnologie dell'ecosistema .NET:

- **Linguaggio**: Visual Basic .NET (VB.NET)
- **Framework**: .NET (Windows Presentation Foundation - WPF)
- **Database**: SQLite (`System.Data.SQLite`)
- **Grafici**: `LiveChartsCore.SkiaSharpView.WPF`

## 🚀 Come Iniziare

### Prerequisiti

- [SDK / Runtime .NET](https://dotnet.microsoft.com/download) installato sul tuo computer.
- Visual Studio (per compilare o modificare il codice sorgente).

### Installazione ed Esecuzione

1. Clona questo repository sul tuo computer locale:
   ```bash
   git clone https://github.com/tiadiff/Deliveroo-Rider-PrestazioneOccasionale.git
   ```
2. Apri la soluzione `deliveroo.slnx` (o il file di progetto `deliveroo.vbproj` nella cartella `deliveroo`) con Visual Studio.
3. Seleziona la configurazione di rilascio (**Release**), come da best practice per le app .NET.
4. Compila ed esegui il progetto premendo `F5` o avviandolo dal menu.
5. Il database SQLite verrà creato e gestito automaticamente al primo avvio dell'applicazione.

## 📸 Interfaccia Utente

L'app fornisce una dashboard centrale da cui è possibile:
- Aggiungere una nuova sessione inserendo i dati relativi ai km percorsi, carburante e importi lordi.
- Visualizzare lo storico nella griglia dati e navigare tra i mesi.
- Consultare la reportistica giornaliera e annuale, supportata dai grafici.

<img width="811" height="489" alt="image" src="https://github.com/user-attachments/assets/63b7c301-b061-4cab-b192-6af290b257bf" />

## 🤝 Contributi

I contributi sono ben accetti! Se hai un'idea per migliorare l'applicazione:

1. Fai un Fork del progetto
2. Crea il tuo Feature Branch (`git checkout -b feature/NuovaFunzione`)
3. Fai il Commit dei tuoi cambiamenti (`git commit -m 'Aggiunta nuova fantastica funzione'`)
4. Fai il Push sul Branch (`git push origin feature/NuovaFunzione`)
5. Apri una Pull Request

## 📄 Licenza

Questo progetto è Open Source. Puoi consultare il codice, modificarlo ed espanderlo secondo le tue necessità.
