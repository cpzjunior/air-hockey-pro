| 🇺🇸 [en](CONTRIBUTING.md) | 🇪🇸 [es](CONTRIBUTING.es.md) | 🇮🇹 [it](CONTRIBUTING.it.md) | 🇧🇷 [pt-BR](CONTRIBUTING.pt-BR.md) | 🤖 [ai](CONTRIBUTING.ai.md) |
|---|---|---|---|---|

# Contribuire

I contributi a Air Hockey Pro sono benvenuti.

Questo è il secondo gioco di una serie didattica, quindi il codice è fatto per essere letto
tanto quanto giocato. I contributi possono includere correzioni di bug, idee di gameplay,
ritocchi al bilanciamento, traduzioni, miglioramenti alla documentazione e codice più
chiaro.

## Issue

Usa le issue per segnalare bug, proporre idee o discutere modifiche importanti.

Per un bug, indica quando possibile:

* Versione del gioco (mostrata nel menu principale) e sistema operativo
* Controllo usato (tastiera, mouse o gamepad)
* Passi per riprodurlo, cosa è successo e cosa ti aspettavi

Per un'idea, spiega la motivazione e come cambia il modo di giocare.

## Pull Request

Mantieni le pull request mirate e spiega cosa è stato cambiato e perché.

Per modifiche importanti (nuove modalità, nuovi tornei, cambi di architettura), apri prima
una issue per discutere la proposta.

Prima di aprire una pull request:

* Esegui `dotnet build` e `dotnet test`. I warning sono errori, quindi la build deve essere
  pulita.
* Gioca la modifica almeno una volta: i test non dicono se qualcosa è divertente.

## Linee Guida per il Codice

I contributi dovrebbero:

* Mantenere `Core/` libero da MonoGame: le regole del gioco restano testabili senza
  finestra.
* Comunicare tramite eventi (`EventBus`) invece di chiamate dirette tra sistemi.
* Documentare ogni membro pubblico con `/// <summary>`; senza, la build fallisce.
* Scrivere ogni `using` esplicitamente (gli implicit using sono disattivati).
* Aggiungere o aggiornare i test in `tests/` per le modifiche in `Core/`.
* Scrivere i commenti del codice in inglese e spiegare il perché, non solo il cosa: c'è chi
  impara da essi.
* Mantenere le modifiche alla fisica in `Core/Match.cs` e `Core/Mallet.cs`, coperte da
  test in `MatchTests`.
* Motivare le modifiche al bilanciamento con dei numeri, per esempio una simulazione di
  molte partite (vedi le [Ricette](docs/03-how-to/README.it.md)).

## Traduzioni

Il gioco e la sua documentazione sono disponibili in inglese, spagnolo, italiano,
portoghese brasiliano e tedesco (solo il gioco).

* Un nuovo testo richiede la sua chiave in tutti i file di
  `src/AirHockeyPro/Content/Lang/`.
* I testi possono usare solo caratteri Latin-1 (l'intervallo incluso nei font) e devono
  essere brevi, perché pulsanti e righe dei menu hanno larghezza fissa.
* Una modifica alla documentazione dovrebbe raggiungere tutte le lingue. Se non riesci a
  tradurla, modifica la versione inglese e segnalalo nella pull request.
* I testi della storia (capitoli, battute dei rivali, epiloghi) fanno parte del gioco: uno
  nuovo richiede anch'esso tutte le lingue.
* I madrelingua sono particolarmente benvenuti per rivedere le traduzioni esistenti.

## Risorse

La grafica è fatta di forme primitive, e tutti i suoni e la musica sono sintetizzati dal
codice. Non aggiungere immagini, suoni, musica o font che non hai il diritto di
condividere. I nuovi font devono avere una licenza che permetta la ridistribuzione, come la
SIL Open Font License.

## Discussioni

Prospettive diverse sono benvenute. Critica idee e codice, non persone, e mantieni le
discussioni costruttive.

## Licenza

Contribuendo, accetti che i tuoi contributi possano essere distribuiti sotto la
[licenza MIT](LICENSE) del progetto.
