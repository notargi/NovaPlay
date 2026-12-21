# NovaPlay

Software semplificato e accessibile per Windows (**JAWS**, **NVDA** e **ZoomText**) per la ricerca, l'anteprima e il download di musica (MP3) e video (MP4) da YouTube.

## Funzionalità principali
- **Accessibilità nativa (UI Automation):** navigazione completa con le frecce, barra menu in alto con `Alt`, interfaccia scura ad alto contrasto e ridimensionamento dinamico dei caratteri (*Normale*, *Grande*, *Molto grande*).
- **Identità visiva coordinata:** icona `NovaPlay` e cartelle Desktop `MUSICA SCARICATA` e `VIDEO SCARICATI` nello stesso arancione ad alta visibilità con simboli blu scuro.
- **Verifica connessione Internet:** avviso chiaro e leggibile da JAWS/NVDA in caso di rete assente.
- **Menu Impostazioni persistente:** gestione aggiornamenti automatici, dimensione caratteri, qualità video (720p/1080p), numero risultati (10/15/25) e segnali acustici di conferma.
- **Aggiornamenti automatici silenziosi:** controllo all'avvio su GitHub Releases con scaricamento, installazione silenziosa zero-clic e riavvio automatico dell'app aggiornata (mantenendo intatti i file scaricati sul Desktop).

## Come sviluppare e rilasciare nuove versioni
1. Scarica i 3 motori una sola volta con `01_SCARICA_MOTORI.bat` (`Tools/` è esclusa da Git).
2. Inserisci il tuo username GitHub in `src/NovaPlay/AppConfig.cs`.
3. Testa rapidamente da Visual Studio Code:
   ```powershell
   dotnet run --project src\NovaPlay
   ```
4. Per rilasciare una nuova versione (es. `1.0.1`), cambia `<Version>1.0.1</Version>` in `src/NovaPlay/NovaPlay.csproj`, lancia `02_COMPILA_E_CREA_INSTALLER.bat` e pubblica `Output\Setup_NovaPlay_1.0.1.exe` in una nuova Release `v1.0.1` su GitHub.
