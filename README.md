# Calcolo guadagni per rider con prestazione occasionale

[![Ultima versione](https://img.shields.io/github/v/release/tiadiff/IT_Deliveroo-Rider-PrestazioneOccasionale?label=versione)](https://github.com/tiadiff/IT_Deliveroo-Rider-PrestazioneOccasionale/releases/latest)
![Windows 10 e 11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6)
[![Licenza MIT](https://img.shields.io/badge/licenza-MIT-blue)](LICENSE)

Un'app gratuita per Windows per i rider di **Deliveroo, Glovo** e simili che lavorano con **prestazione occasionale**. Inserisci incasso e chilometri, e vedi quanto arriva sul conto dopo la **ritenuta d'acconto del 20%** e quanto resta tolto il carburante.

![Riepilogo della giornata di un rider con prestazione occasionale: lordo, bonifico dopo la ritenuta del 20%, carburante, credito per il 730 e guadagno netto](docs/images/calcolo-guadagni-rider-prestazione-occasionale.png)

**[Scarica l'app](https://github.com/tiadiff/IT_Deliveroo-Rider-PrestazioneOccasionale/releases/latest)** · [Come si usa](#come-si-usa) · [Come fa i conti](#come-fa-i-conti) · [Domande frequenti](#domande-frequenti)

**Ti serve un conto al volo, anche dal telefono?** C'è il [calcolatore web](https://tiadiff.github.io/calcolo-tasse-rider/prestazione-occasionale/), con le stesse formule e senza installare niente.

Hai la partita IVA? Usa la [versione per il regime forfettario](https://github.com/tiadiff/IT_Deliveroo-Rider-P.IVA), con INPS e imposta sostitutiva.

## Cosa fa

- **Registra le sessioni:** incasso, consegne, chilometri, consumo del mezzo e prezzo del carburante di quel giorno.
- **Separa il bonifico dal guadagno:** quanto ti viene pagato e quanto ti resta dopo il pieno.
- **Tiene il conto delle ritenute** che potrai far valere nel 730.
- **Riassume** per giorno, settimana, mese e anno.
- **Dà un voto da 1 a 10** a ogni periodo, in base a quanto il carburante pesa sull'incasso.
- **I dati restano sul tuo PC.** Nessun account e nessun invio in rete.
- **Tema chiaro e scuro.**

## Come si usa

1. Scarica lo ZIP dell'[ultima versione](https://github.com/tiadiff/IT_Deliveroo-Rider-PrestazioneOccasionale/releases/latest), estrailo e avvia `deliveroo.exe`. Serve il [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/it-it/download/dotnet/10.0).
2. In **Sessione** inserisci i dati della giornata.
3. In **Giorno**, **Settimana**, **Mese** e **Anno** trovi i conti.
4. In **Storico** puoi correggere o cancellare le sessioni.

## Come fa i conti

| Voce | Calcolo |
| :--- | :--- |
| Ritenuta d'acconto | incasso lordo × 20% |
| Bonifico | incasso lordo − ritenuta |
| Carburante | chilometri ÷ consumo (km/l) × prezzo al litro |
| **Netto** | **bonifico − carburante** |

**Un esempio.** Con 169,00 € di incasso e 41,18 € di carburante, la ritenuta è 33,80 € e il bonifico 135,20 €. Restano 94,02 €.

La ritenuta è un anticipo sulle imposte. Con la dichiarazione dei redditi può tornare indietro, in tutto o in parte, secondo il tuo reddito dell'anno.

> Sono stime, utili per organizzarsi. L'app non calcola i contributi INPS dovuti quando i compensi occasionali superano 5.000 € in un anno. Per la dichiarazione rivolgiti a un CAF o a un commercialista.

## Domande frequenti

**Vado in bici o con un mezzo elettrico.** Lascia a zero il consumo: il carburante non viene contato.

**Le regole del 2026 cambiano i conti?** Sì, se il rapporto con la piattaforma diventa da dipendente: in quel caso tasse e contributi li trattiene l'azienda. [Che cosa è cambiato](https://tiadiff.github.io/calcolo-tasse-rider/prestazione-occasionale/#regole-2026).

**Come faccio una copia dei dati?** Sono nel file `deliveroo.db`, nella cartella dell'app. Copialo, e rimettilo al suo posto dopo un aggiornamento.

## Compilare dal codice

Servono Windows e il [.NET 10 SDK](https://dotnet.microsoft.com/it-it/download/dotnet/10.0).

```powershell
git clone https://github.com/tiadiff/IT_Deliveroo-Rider-PrestazioneOccasionale.git
cd IT_Deliveroo-Rider-PrestazioneOccasionale
dotnet run --project deliveroo/deliveroo.vbproj -c Release
```

L'app è scritta in VB.NET con WPF e SQLite.

## Contribuire

Hai trovato un errore nei conti o ti manca una funzione? Apri una [issue](https://github.com/tiadiff/IT_Deliveroo-Rider-PrestazioneOccasionale/issues), anche se non sai programmare.

## Licenza

[MIT](LICENSE). Progetto indipendente, non affiliato a Deliveroo o Glovo.
