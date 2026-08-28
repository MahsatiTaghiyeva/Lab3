//TAPŞIRIQ 1 — E-MAIL YOXLANIŞI
//FixEmail adlı metod yaradın.
string email = "test.user@code.edu.az";
Console.WriteLine(FixEmail(email)); 
bool FixEmail(string email)
{
    // E-mail boş ola bilməz.
    bool result = true;
    if (string.IsNullOrEmpty(email))
    {
        result = false; 
    }
    // E-mail daxilində @ simvolu olmalıdır.
    else if (!email.Contains('@'))
    {
        result = false;
    }
    // @ simvolundan sonra . simvolu olmalıdır.
    else {
        int index = email.IndexOf('@');
        if(index == email.Length - 1 || !email.Substring(index).Contains('.'))
        {
            result = false;
        }
    }
    //@ simvolundan sağ tərəfdə qalan hissə domain olaraq geri qaytarılmalıdır.
    if (result)
    {
        int index = email.IndexOf('@');
        string domain = email.Substring(index + 1);
        Console.WriteLine($"Domain: {domain}");
        //email dəyişənində isə yalnız @ simvolunun sol tərəfindəki hissə qalmalıdır.
        string deyishen = email.Substring(0, index);
        //email dəyişənində isə yalnız @ simvolunun sol tərəfindəki hissə qalmalıdır.
        Console.WriteLine($"Dəyişən: {deyishen}");
    }
    return result;
}
