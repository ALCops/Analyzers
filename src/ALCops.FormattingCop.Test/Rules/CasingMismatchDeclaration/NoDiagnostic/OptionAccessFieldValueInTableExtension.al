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

tableextension 50100 MyTableExtension extends MyTable
{
    fields
    {
        field(50100; "My Extension Field"; Enum MyEnum) { }
    }

    procedure MyExtensionProcedure()
    begin
        Status := [|Status|]::[|Released|];
        Rec."My Extension Field" := Rec.[|"My Extension Field"|]::[|Released|];
        "My Extension Field" := [|"My Extension Field"|]::[|Released|];
    end;
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyRecord: Record MyTable)
    begin
        MyRecord."My Extension Field" := MyRecord.[|"My Extension Field"|]::[|Released|];
    end;
}