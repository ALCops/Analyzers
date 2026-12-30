namespace MyNs;

table 50000 MyTable
{
    fields
    {
        field(1; "My Fld"; Code[20]) { }
    }
}

table 50001 MyOtherTable
{
    fields
    {
        field(1; MyField; Code[20])
        {
            TableRelation = [|myns|].[|mytable|].[|"my fld"|];
        }
    }
}
