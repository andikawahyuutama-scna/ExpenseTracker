using System;
using System.Collections.Generic;

class Expense
{
    public int Id { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public double Amount { get; set; }

    public Expense(
        int id,
        string description,
        string category,
        double amount)
    {
        Id = id;
        Description = description;
        Category = category;
        Amount = amount;
    }
}

class Program
{
    static List<Expense> expenses = new List<Expense>();
    static int nextId = 1;

    static void Main()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("==============================");
            Console.WriteLine("      EXPENSE TRACKER");
            Console.WriteLine("==============================");
            Console.WriteLine("1. Tambah Pengeluaran");
            Console.WriteLine("2. Lihat Pengeluaran");
            Console.WriteLine("3. Hapus Pengeluaran");
            Console.WriteLine("4. Lihat Total Pengeluaran");
            Console.WriteLine("5. Keluar");
            Console.WriteLine("==============================");

            Console.Write("Pilih menu: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddExpense();
                    break;

                case "2":
                    ShowExpenses();
                    break;

                case "3":
                    DeleteExpense();
                    break;

                case "4":
                    ShowTotal();
                    break;

                case "5":
                    Console.WriteLine("Program selesai.");
                    return;

                default:
                    Console.WriteLine("Menu tidak tersedia.");
                    Pause();
                    break;
            }
        }
    }

    static void AddExpense()
    {
        Console.Clear();

        Console.WriteLine("=== TAMBAH PENGELUARAN ===");

        Console.Write("Deskripsi: ");
        string? description = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(description))
        {
            Console.WriteLine("Deskripsi tidak boleh kosong.");
            Pause();
            return;
        }

        Console.Write("Kategori: ");
        string? category = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(category))
        {
            Console.WriteLine("Kategori tidak boleh kosong.");
            Pause();
            return;
        }

        Console.Write("Jumlah: ");

        if (!double.TryParse(
                Console.ReadLine(),
                out double amount))
        {
            Console.WriteLine("Jumlah harus berupa angka.");
            Pause();
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Jumlah harus lebih dari 0.");
            Pause();
            return;
        }

        Expense expense = new Expense(
            nextId,
            description,
            category,
            amount
        );

        expenses.Add(expense);

        nextId++;

        Console.WriteLine();
        Console.WriteLine("Pengeluaran berhasil ditambahkan.");

        Pause();
    }

    static void ShowExpenses()
    {
        Console.Clear();

        Console.WriteLine("=== DAFTAR PENGELUARAN ===");

        if (expenses.Count == 0)
        {
            Console.WriteLine("Belum ada pengeluaran.");
            Pause();
            return;
        }

        foreach (Expense expense in expenses)
        {
            Console.WriteLine();
            Console.WriteLine($"ID          : {expense.Id}");
            Console.WriteLine($"Deskripsi   : {expense.Description}");
            Console.WriteLine($"Kategori    : {expense.Category}");
            Console.WriteLine($"Jumlah      : Rp {expense.Amount:N0}");
            Console.WriteLine("------------------------------");
        }

        Pause();
    }

    static void DeleteExpense()
    {
        Console.Clear();

        Console.WriteLine("=== HAPUS PENGELUARAN ===");

        if (expenses.Count == 0)
        {
            Console.WriteLine("Belum ada pengeluaran.");
            Pause();
            return;
        }

        foreach (Expense expense in expenses)
        {
            Console.WriteLine(
                $"{expense.Id}. " +
                $"{expense.Description} - " +
                $"Rp {expense.Amount:N0}"
            );
        }

        Console.WriteLine();

        Console.Write("Masukkan ID: ");

        if (!int.TryParse(
                Console.ReadLine(),
                out int id))
        {
            Console.WriteLine("ID harus berupa angka.");
            Pause();
            return;
        }

        Expense? expenseToDelete =
            expenses.Find(e => e.Id == id);

        if (expenseToDelete == null)
        {
            Console.WriteLine("Pengeluaran tidak ditemukan.");
            Pause();
            return;
        }

        expenses.Remove(expenseToDelete);

        Console.WriteLine(
            "Pengeluaran berhasil dihapus."
        );

        Pause();
    }

    static void ShowTotal()
    {
        Console.Clear();

        Console.WriteLine("=== TOTAL PENGELUARAN ===");

        double total = 0;

        foreach (Expense expense in expenses)
        {
            total += expense.Amount;
        }

        Console.WriteLine();
        Console.WriteLine(
            $"Total: Rp {total:N0}"
        );

        Pause();
    }

    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine(
            "Tekan tombol apa saja untuk kembali..."
        );

        Console.ReadKey();
    }
}