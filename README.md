# Kozmetički salon

Veb aplikacija za pregled usluga i zakazivanje tretmana u kozmetičkom salonu.

Klijent može da pregleda cenovnik, izabere uslugu i kozmetičara, proveri
slobodne termine i zakaže ili otkaže tretman. Kozmetičar ima uvid u svoj
dnevni raspored, a administrator uređuje ponudu usluga i smene zaposlenih.

## ER Dijagram
[[er-dijagram.drawio](https://github.com/user-attachments/files/35210472/er-dijagram.drawio)](https://chatgpt.com/library?file_id=libfile_94b8341aeab88191bbceb0dd15257e95&account_id=personal)

<img width="1920" height="1180" alt="image" src="https://github.com/user-attachments/assets/4fc0c6e7-ce50-4a45-b04e-fdc666bc8d15" />



## Funkcionalni zahtevi

| ID | Funkcionalnost | Opis |
|---|---|---|
| 1 | Prijava | Korisnik se prijavljuje pomoću mejla i lozinke. |
| 2 | Registracija | Klijent kreira nalog unosom imena, prezimena, mejla i lozinke. |
| 3 | Upravljanje uslugama (CRUD) | Administrator dodaje, pregleda i menja usluge. Može da obriše uslugu ako za nju nema zakazivanja. |
| 4 | Validacija podataka | Cena usluge mora biti veća od nule. Klijent može da zakaže samo slobodan termin. |
| 5 | Jedinično testiranje | Testovima se proverava da aplikacija odbija neispravnu cenu i zakazivanje zauzetog termina. |
| 6 | Pretraga usluga | Klijent pretražuje cenovnik po nazivu usluge. |
| 7 | Zakazivanje termina | Klijent bira uslugu i slobodan termin, pa potvrđuje zakazivanje. |
| 8 | Pregled i otkazivanje | Klijent vidi svoja zakazivanja i može da otkaže budući termin. Administrator ima pregled svih zakazivanja. |

## Planirane tehnologije

- Blazor za korisnički interfejs
- ASP.NET Core za poslovnu logiku
- Entity Framework Core i SQL Server za rad sa podacima
- xUnit za jedinične testove<?xml version='1.0' encoding='utf-8'?>
<mxfile host="app.diagrams.net">
  <diagram name="Kozmetički salon" id="salon">
    <mxGraphModel pageWidth="960" pageHeight="590" page="1" grid="1" gridSize="10">
      <root>
        <mxCell id="0" />
        <mxCell id="1" parent="0" />
        <mxCell id="title" value="Kozmetički salon" parent="1" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=23;fontStyle=1;fontColor=#233748;">
          <mxGeometry as="geometry" x="32" y="15" width="890" height="32" />
        </mxCell>
        <mxCell id="sub" value="ER dijagram baze podataka" parent="1" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=15;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="32" y="52" width="890" height="20" />
        </mxCell>
        <mxCell id="Korisnik" value="" parent="1" vertex="1" style="group;">
          <mxGeometry as="geometry" x="30" y="105" width="246" height="177" />
        </mxCell>
        <mxCell id="Korisnikbg" value="" parent="Korisnik" vertex="1" style="rounded=0;fillColor=#ffffff;strokeColor=#708797;">
          <mxGeometry as="geometry" x="0" y="0" width="246" height="177" />
        </mxCell>
        <mxCell id="Korisnikhead" value="" parent="Korisnik" vertex="1" style="rounded=0;fillColor=#dceaf2;strokeColor=#708797;">
          <mxGeometry as="geometry" x="0" y="0" width="246" height="33" />
        </mxCell>
        <mxCell id="Korisnikt" value="Korisnik" parent="Korisnik" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=16;fontStyle=1;fontColor=#233748;">
          <mxGeometry as="geometry" x="10" y="0" width="226" height="33" />
        </mxCell>
        <mxCell id="Korisnikk0" value="PK" parent="Korisnik" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=12;fontStyle=1;fontColor=#3a607c;">
          <mxGeometry as="geometry" x="10" y="33" width="36" height="24" />
        </mxCell>
        <mxCell id="Korisnikf0" value="KorisnikId" parent="Korisnik" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="33" width="186" height="24" />
        </mxCell>
        <mxCell id="Korisnikf1" value="Ime" parent="Korisnik" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="57" width="186" height="24" />
        </mxCell>
        <mxCell id="Korisnikf2" value="Prezime" parent="Korisnik" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="81" width="186" height="24" />
        </mxCell>
        <mxCell id="Korisnikf3" value="Email" parent="Korisnik" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="105" width="186" height="24" />
        </mxCell>
        <mxCell id="Korisnikf4" value="LozinkaHash" parent="Korisnik" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="129" width="186" height="24" />
        </mxCell>
        <mxCell id="Korisnikf5" value="Uloga" parent="Korisnik" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="153" width="186" height="24" />
        </mxCell>
        <mxCell id="Termin" value="" parent="1" vertex="1" style="group;">
          <mxGeometry as="geometry" x="357" y="105" width="246" height="105" />
        </mxCell>
        <mxCell id="Terminbg" value="" parent="Termin" vertex="1" style="rounded=0;fillColor=#ffffff;strokeColor=#708797;">
          <mxGeometry as="geometry" x="0" y="0" width="246" height="105" />
        </mxCell>
        <mxCell id="Terminhead" value="" parent="Termin" vertex="1" style="rounded=0;fillColor=#dceaf2;strokeColor=#708797;">
          <mxGeometry as="geometry" x="0" y="0" width="246" height="33" />
        </mxCell>
        <mxCell id="Termint" value="Termin" parent="Termin" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=16;fontStyle=1;fontColor=#233748;">
          <mxGeometry as="geometry" x="10" y="0" width="226" height="33" />
        </mxCell>
        <mxCell id="Termink0" value="PK" parent="Termin" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=12;fontStyle=1;fontColor=#3a607c;">
          <mxGeometry as="geometry" x="10" y="33" width="36" height="24" />
        </mxCell>
        <mxCell id="Terminf0" value="TerminId" parent="Termin" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="33" width="186" height="24" />
        </mxCell>
        <mxCell id="Terminf1" value="Datum" parent="Termin" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="57" width="186" height="24" />
        </mxCell>
        <mxCell id="Terminf2" value="VremePocetka" parent="Termin" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="81" width="186" height="24" />
        </mxCell>
        <mxCell id="Usluga" value="" parent="1" vertex="1" style="group;">
          <mxGeometry as="geometry" x="684" y="105" width="246" height="105" />
        </mxCell>
        <mxCell id="Uslugabg" value="" parent="Usluga" vertex="1" style="rounded=0;fillColor=#ffffff;strokeColor=#708797;">
          <mxGeometry as="geometry" x="0" y="0" width="246" height="105" />
        </mxCell>
        <mxCell id="Uslugahead" value="" parent="Usluga" vertex="1" style="rounded=0;fillColor=#dceaf2;strokeColor=#708797;">
          <mxGeometry as="geometry" x="0" y="0" width="246" height="33" />
        </mxCell>
        <mxCell id="Uslugat" value="Usluga" parent="Usluga" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=16;fontStyle=1;fontColor=#233748;">
          <mxGeometry as="geometry" x="10" y="0" width="226" height="33" />
        </mxCell>
        <mxCell id="Uslugak0" value="PK" parent="Usluga" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=12;fontStyle=1;fontColor=#3a607c;">
          <mxGeometry as="geometry" x="10" y="33" width="36" height="24" />
        </mxCell>
        <mxCell id="Uslugaf0" value="UslugaId" parent="Usluga" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="33" width="186" height="24" />
        </mxCell>
        <mxCell id="Uslugaf1" value="Naziv" parent="Usluga" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="57" width="186" height="24" />
        </mxCell>
        <mxCell id="Uslugaf2" value="Cena" parent="Usluga" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="81" width="186" height="24" />
        </mxCell>
        <mxCell id="Zakazivanje" value="" parent="1" vertex="1" style="group;">
          <mxGeometry as="geometry" x="357" y="340" width="246" height="153" />
        </mxCell>
        <mxCell id="Zakazivanjebg" value="" parent="Zakazivanje" vertex="1" style="rounded=0;fillColor=#ffffff;strokeColor=#708797;">
          <mxGeometry as="geometry" x="0" y="0" width="246" height="153" />
        </mxCell>
        <mxCell id="Zakazivanjehead" value="" parent="Zakazivanje" vertex="1" style="rounded=0;fillColor=#dceaf2;strokeColor=#708797;">
          <mxGeometry as="geometry" x="0" y="0" width="246" height="33" />
        </mxCell>
        <mxCell id="Zakazivanjet" value="Zakazivanje" parent="Zakazivanje" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=16;fontStyle=1;fontColor=#233748;">
          <mxGeometry as="geometry" x="10" y="0" width="226" height="33" />
        </mxCell>
        <mxCell id="Zakazivanjek0" value="PK" parent="Zakazivanje" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=12;fontStyle=1;fontColor=#3a607c;">
          <mxGeometry as="geometry" x="10" y="33" width="36" height="24" />
        </mxCell>
        <mxCell id="Zakazivanjef0" value="ZakazivanjeId" parent="Zakazivanje" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="33" width="186" height="24" />
        </mxCell>
        <mxCell id="Zakazivanjek1" value="FK" parent="Zakazivanje" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=12;fontStyle=1;fontColor=#3a607c;">
          <mxGeometry as="geometry" x="10" y="57" width="36" height="24" />
        </mxCell>
        <mxCell id="Zakazivanjef1" value="KorisnikId" parent="Zakazivanje" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="57" width="186" height="24" />
        </mxCell>
        <mxCell id="Zakazivanjek2" value="FK" parent="Zakazivanje" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=12;fontStyle=1;fontColor=#3a607c;">
          <mxGeometry as="geometry" x="10" y="81" width="36" height="24" />
        </mxCell>
        <mxCell id="Zakazivanjef2" value="TerminId" parent="Zakazivanje" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="81" width="186" height="24" />
        </mxCell>
        <mxCell id="Zakazivanjek3" value="FK" parent="Zakazivanje" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=12;fontStyle=1;fontColor=#3a607c;">
          <mxGeometry as="geometry" x="10" y="105" width="36" height="24" />
        </mxCell>
        <mxCell id="Zakazivanjef3" value="UslugaId" parent="Zakazivanje" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="105" width="186" height="24" />
        </mxCell>
        <mxCell id="Zakazivanjef4" value="Status" parent="Zakazivanje" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="52" y="129" width="186" height="24" />
        </mxCell>
        <mxCell id="edge0" parent="1" source="Korisnik" target="Zakazivanje" edge="1" style="edgeStyle=none;startArrow=none;endArrow=none;strokeColor=#50677c;exitX=0.5;exitY=1;entryX=0;entryY=0.38562091503267976;">
          <mxGeometry as="geometry" relative="1">
            <Array as="points">
              <mxPoint x="153" y="399" />
            </Array>
          </mxGeometry>
        </mxCell>
        <mxCell id="m00" value="1" parent="1" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=13;fontStyle=1;fontColor=#233748;">
          <mxGeometry as="geometry" x="161" y="284" width="46" height="20" />
        </mxCell>
        <mxCell id="m01" value="0..N" parent="1" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=13;fontStyle=1;fontColor=#233748;">
          <mxGeometry as="geometry" x="306" y="374" width="46" height="20" />
        </mxCell>
        <mxCell id="edge1" parent="1" source="Termin" target="Zakazivanje" edge="1" style="edgeStyle=none;startArrow=none;endArrow=none;strokeColor=#50677c;exitX=0.5;exitY=1;entryX=0.5;entryY=0;">
          <mxGeometry as="geometry" relative="1" />
        </mxCell>
        <mxCell id="m10" value="1" parent="1" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=13;fontStyle=1;fontColor=#233748;">
          <mxGeometry as="geometry" x="489" y="212" width="46" height="20" />
        </mxCell>
        <mxCell id="m11" value="0..N" parent="1" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=13;fontStyle=1;fontColor=#233748;">
          <mxGeometry as="geometry" x="489" y="315" width="46" height="20" />
        </mxCell>
        <mxCell id="edge2" parent="1" source="Usluga" target="Zakazivanje" edge="1" style="edgeStyle=none;startArrow=none;endArrow=none;strokeColor=#50677c;exitX=0.5;exitY=1;entryX=1;entryY=0.38562091503267976;">
          <mxGeometry as="geometry" relative="1">
            <Array as="points">
              <mxPoint x="807" y="399" />
            </Array>
          </mxGeometry>
        </mxCell>
        <mxCell id="m20" value="1" parent="1" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=13;fontStyle=1;fontColor=#233748;">
          <mxGeometry as="geometry" x="815" y="212" width="46" height="20" />
        </mxCell>
        <mxCell id="m21" value="0..N" parent="1" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=13;fontStyle=1;fontColor=#233748;">
          <mxGeometry as="geometry" x="610" y="374" width="46" height="20" />
        </mxCell>
        <mxCell id="legend" value="PK = primarni ključ      FK = strani ključ      0..N = nula ili više zakazivanja" parent="1" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="32" y="531" width="910" height="22" />
        </mxCell>
        <mxCell id="rule" value="Pravilo: jedan termin može imati najviše jedno aktivno zakazivanje." parent="1" vertex="1" style="text;strokeColor=none;fillColor=none;align=left;verticalAlign=middle;spacing=0;fontFamily=Helvetica;fontSize=14;fontStyle=0;fontColor=#233748;">
          <mxGeometry as="geometry" x="32" y="555" width="920" height="22" />
        </mxCell>
      </root>
    </mxGraphModel>
  </diagram>
</mxfile>
