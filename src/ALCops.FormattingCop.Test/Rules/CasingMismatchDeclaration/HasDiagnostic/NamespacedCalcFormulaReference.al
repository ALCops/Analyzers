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
        field(1; MyKey; Code[20]) { }
        field(2; MyExists; Boolean)
        {
            FieldClass = FlowField;
            CalcFormula = exist([|myns|].[|mytable|] where("My Fld" = field(MyKey)));
        }
        field(3; MyLookup; Code[20])
        {
            FieldClass = FlowField;
            CalcFormula = lookup([|myns|].[|mytable|].[|"my fld"|] where("My Fld" = field(MyKey)));
        }
    }
}
