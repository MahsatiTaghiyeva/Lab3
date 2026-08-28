//RepairNames adlı metod yaradın.
string wreckedNames = "?yX?N;F?tEH;yuSif;k?MR?n";
Console.WriteLine(RepairNames(wreckedNames.Split(';')));
string RepairNames(string[] names)
{
    // ? simvollarını a hərfi ilə əvəz etməlidir.
    for(int i = 0; i < names.Length; i++)
    {
        names[i] = names[i].Replace('?', 'a');
    }
    // Hər bir adın ilk hərfi böyük olmalıdır.
    //Adın digər hərfləri kiçik olmalıdır.
    names.ToArray();
    for(int i = 0; i < names.Length; i++)
    {
        names[i] = char.ToUpper(names[i][0]) + names[i].Substring(1).ToLower();
    }
    // Adlar ; simvolu ilə ayrılmışdır.
    string repairedNames = string.Join(";", names);
    // Nəticədə adlar , simvolu ilə ayrılmış string şəklində
    //qaytarılmalıdır.
    return string.Join(",", names);

}