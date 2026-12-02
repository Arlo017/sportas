# L5 savarankiška užduotis – Sportas

C# (.NET Framework 4.7.2) konsolinė programa (5 laboratorinio darbo 4 savarankiška užduotis).

## Užduotis

Duota informacija apie krepšininkus, futbolininkus ir komandas. Reikia atrinkti **nurodyto miesto** komandų žaidėjus, kurie:

- žaidė **visose** savo komandos rungtynėse;
- įmetė taškų (įmušė įvarčių) **ne mažiau nei vidurkis**.

Vidurkis skaičiuojamas atskirai krepšininkams (taškai) ir futbolininkams (įvarčiai), nes šių skaičių tarpusavyje lyginti negalima.

## Klasės

```
Player (abstract)   komanda, pavardė, vardas, gimimo data, rungtynės, taškai/įvarčiai
├── Basketball      + atkovoti kamuoliai, rezultatyvūs perdavimai
└── Football        + geltonos kortelės

Team                pavadinimas, miestas, treneris, rungtynės
```

| Failas | Paskirtis |
|---|---|
| `Player.cs` | abstrakti bazinė žaidėjo klasė |
| `Basketball.cs`, `Football.cs` | išvestinės klasės su savo savybėmis |
| `Team.cs` | komanda (be paveldėjimo: komanda nėra žaidėjas) |
| `PlayersContainer.cs` | dinaminis masyvas žaidėjams: `Add`, `Get`, `Count` |
| `Register.cs` | vidurkių skaičiavimas, komandos paieška pagal pavadinimą, atrinkimas pagal miestą |
| `InOut.cs` | `ReadPlayers` (su `switch` pagal tipą), `ReadTeams`, `PrintPlayers` |
| `Program.cs` | `Main` |

## Duomenų failai

**`Players.csv`** – visi žaidėjai viename faile, pirmas stulpelis nurodo tipą:
```
BASKETBALL;komanda;pavardė;vardas;gimimo data;rungtynės;taškai;atkovoti kamuoliai;perdavimai
FOOTBALL;komanda;pavardė;vardas;gimimo data;rungtynės;įvarčiai;geltonos kortelės
```

**`Komandos.csv`** – `pavadinimas;miestas;treneris;žaistų rungtynių skaičius`

## Rezultato pavyzdys

Įvedus `Kaunas` (krepšininkų vidurkis 316,33, futbolininkų 5,00):
```
| Krepsinis  | Zalgiris          | Lekavicius   | Lukas      | 1994-03-30 |        30 |    412 |        65 |        140 |        - |
| Futbolas   | Kauno Zalgiris    | Lasickas     | Justas     | 1997-10-06 |        20 |      7 |         - |          - |        3 |
```

## Kaip paleisti

1. Atidaryti `sportas.l5.sln` su Visual Studio.
2. Paleisti (F5). Duomenų failai kompiliuojant automatiškai nukopijuojami į `bin\Debug`.
3. Įvesti miestą taip, kaip jis įrašytas faile: `Kaunas`, `Vilnius`, `Klaipeda` arba `Gargzdai` (didžiosios ir mažosios raidės nesvarbios).
