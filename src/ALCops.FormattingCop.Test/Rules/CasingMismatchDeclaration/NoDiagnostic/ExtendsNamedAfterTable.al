table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

tableextension 50100 MyTableExt extends mytable
{
    var
        [|mytable|]: Integer;
}