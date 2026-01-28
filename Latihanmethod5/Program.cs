string pilihan;
decimal hasil;


decimal konversisuhu(decimal celcius)
{
    return 1.8m * celcius + 32;
}

decimal konversijarak(decimal kilometer)
{
    return kilometer * 0.62m;
}

decimal konversimatauang(decimal idr, decimal rate = 16000m)
{
    return idr * rate;
}

while (true)
{
    Console.WriteLine("Pilih konversi yang diinginkan:");
    Console.WriteLine("[1] Konversi Suhu (Celsius ke Fahrenheit)");
    Console.WriteLine("[2] Konversi Jarak (Kilometer ke Miles)");
    Console.WriteLine("[3] Konversi Mata Uang (IDR ke USD)");
    Console.WriteLine("[4] Keluar");
    Console.Write("Masukkan pilihan (0-4) ");
    Console.Write("Pilihan Anda: ");
    pilihan = Console.ReadLine();
    if (pilihan == "1")
    {
        Console.Write("Masukan suhu celcius: ");
        decimal celcius = decimal.Parse(Console.ReadLine());


        hasil = konversisuhu(celcius);
        Console.WriteLine($"Hasil: {hasil} F");
    }
    else if (pilihan == "2")
    {
        Console.Write("Masukkan jarak dalam Kilometer: ");
        decimal kilometer = decimal.Parse(Console.ReadLine());

        hasil = konversijarak(kilometer);
        Console.WriteLine($"Hasil: {hasil} Miles");
    }
    else if (pilihan == "3")
    {
        Console.Write("Masukkan jumlah dalam IDR: ");
        decimal idr = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Nilai rate Saat ini rp 16000. Apakah ingin mengubah rate? (y/n)");
        hasil = konversimatauang(idr);
        Console.WriteLine($"Hasil: {hasil} USD");
        if (pilihan.ToUpper() == "y") ;

    }
    else if (pilihan == "4")
    {
        break;
    }
    else
    {
        Console.WriteLine("Pilihan tidak valid. Silakan coba lagi.");
    }
}

 