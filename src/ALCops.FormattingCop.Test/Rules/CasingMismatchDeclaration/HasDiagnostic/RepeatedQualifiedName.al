table 50000 MyTable
{
    fields
    {
        field(1; MyField; Code[20])
        {
            TableRelation = T.[|"my fld"|];
        }
        field(2; MyOtherField; Code[20])
        {
            TableRelation = T."My Fld";
        }
        field(3; MyThirdField; Code[20])
        {
            TableRelation = T.[|"my fld"|];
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
