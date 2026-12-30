namespace MyNs;

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Code[20])
        {
            TableRelation = T.[|"my fld"|];
        }
        field(2; MyReason; Enum MyNs.Reason) { }
    }
}

table 50001 T
{
    fields
    {
        field(1; "My Fld"; Code[20]) { }
    }
}

enum 50000 Reason
{
    value(0; None) { }
}
