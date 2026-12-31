namespace MyNs;

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}

tableextension 50000 MyTableExt extends [|myns|].MyTable
{
}
