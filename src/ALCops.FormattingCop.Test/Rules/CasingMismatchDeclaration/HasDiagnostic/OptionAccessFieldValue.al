enum 50100 MyEnum
{
    value(0; Open) { }
    value(1; Released) { }
}

table 50100 MyTable
{
    fields
    {
        field(1; "My Enum"; Enum MyEnum) { }
        field(2; "My Option"; Option)
        {
            OptionMembers = First,Second,"Third One";
        }
    }

    procedure MyTableProcedure()
    begin
        [|"my enum"|] := [|"MY ENUM"|]::[|released|];
        Rec."My Option" := Rec.[|"my option"|]::[|second|];
    end;
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        MyOption: Option Red,Green;
    begin
        MyTable."My Enum" := [|mytable|].[|"my enum"|]::[|released|];
        MyTable."My Option" := MyTable.[|"my option"|]::[|second|];
        MyTable.SetRange("My Option", MyTable."My Option"::[|"third one"|]);
        MyOption := [|myoption|]::[|green|];
    end;
}