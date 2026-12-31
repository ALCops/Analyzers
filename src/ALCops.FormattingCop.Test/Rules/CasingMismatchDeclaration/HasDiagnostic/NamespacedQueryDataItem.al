namespace MyNs;

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}

query 50000 MyQuery
{
    elements
    {
        dataitem(MyItem; [|myns|].MyTable)
        {
            column(MyField; MyField) { }
        }
    }
}
