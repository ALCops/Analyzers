enum 50100 MyEnum
{
    value(0; Open) { }
    value(1; Released) { }
}

table 50100 MyTable
{
    fields
    {
        field(1; Status; Enum MyEnum) { }
        field(2; "My Option"; Option)
        {
            OptionMembers = First,Second;
        }
    }

    procedure MyTableProcedure()
    begin
        Status := this.[|status|]::[|released|];
        "My Option" := this.[|"my option"|]::[|second|];
    end;
}