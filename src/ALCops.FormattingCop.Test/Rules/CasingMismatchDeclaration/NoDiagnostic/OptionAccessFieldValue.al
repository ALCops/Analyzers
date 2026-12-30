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
        [|"My Enum"|] := [|"My Enum"|]::[|Released|];
        Rec."My Option" := Rec.[|"My Option"|]::[|Second|];
    end;
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        MyOption: Option Red,Green;
    begin
        MyTable."My Enum" := [|MyTable|].[|"My Enum"|]::[|Released|];
        MyTable."My Option" := MyTable.[|"My Option"|]::[|Second|];
        MyTable.SetRange("My Option", MyTable."My Option"::[|"Third One"|]);
        MyOption := [|MyOption|]::[|Green|];
    end;
}