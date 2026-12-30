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
}

codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        Rec.Status := [|rec|].[|status|]::[|released|];
        Rec."My Option" := Rec.[|"my option"|]::[|second|];
    end;
}