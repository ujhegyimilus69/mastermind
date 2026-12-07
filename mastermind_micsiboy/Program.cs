async Task bekoszones() // így kell lefuttatni: "await bekoszones();" , async-await kell egymáshoz , Task = itt nem sokat használ, de a jövőben fejeződik be
{
    string bekoszones = "Üdvözöl a MasterMind!!! \n" +
        "\n" +
        "";

    foreach (char betu in bekoszones)
    {
        Console.Write(betu);
        await Task.Delay(50); // 50 ms késleltetés betűnként
    }
    
}

await bekoszones();

char valasztas;

do
{
    valasztas = fomenu();
    switch (valasztas) {
        case '1':
           // Jatek();
            break;
        case 's' or 'S':
            // Szabalyok();
            break;
        case 'k' or 'K':
            // Kilepes();
            break;

    }
} while (valasztas != 'k' && valasztas != 'K');

char fomenu()
{
    Console.WriteLine("Mit szeretnél?\n" +
        "[1] Új játék \n" +
        "[S] Szabályok \n" +
        "[K] Kilépés \n" +
        "Mit szeretnél: "); ;
    char billentyu = Console.ReadKey().KeyChar;
    Console.WriteLine();
    return billentyu;

}



