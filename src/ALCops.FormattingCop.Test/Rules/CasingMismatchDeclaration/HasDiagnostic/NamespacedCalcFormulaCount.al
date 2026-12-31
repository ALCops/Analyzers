namespace MyNs;

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}

table 50001 MyOtherTable
{
    fields
    {
        field(1; MyKey; Code[20]) { }
        field(2; MyCount; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count([|myns|].MyTable where(MyField = field(MyKey)));
        }
    }
}
