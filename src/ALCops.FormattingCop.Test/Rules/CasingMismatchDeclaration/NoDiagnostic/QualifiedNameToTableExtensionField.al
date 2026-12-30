table 50000 MyTable
{
    fields
    {
        field(1; MyField; Code[20])
        {
            TableRelation = [|T|].[|"Ext Fld"|];
        }
    }
}

table 50001 T
{
    fields
    {
        field(1; "My Fld"; Code[20]) { }
    }
}

tableextension 50000 TExt extends T
{
    fields
    {
        field(50000; "Ext Fld"; Code[20]) { }
    }
}
