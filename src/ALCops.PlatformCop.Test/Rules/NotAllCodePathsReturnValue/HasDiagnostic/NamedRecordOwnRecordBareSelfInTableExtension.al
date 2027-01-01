table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Counter; Integer) { }
    }

    procedure MyProcedure()
    begin
    end;
}

tableextension 50101 MyTableExtension extends MyTable
{
    procedure [|BuildWithField|]() Result: Record MyTable
    begin
        "No." := 'A';
    end;

    procedure [|BuildWithVarArgument|](Txt: Text) Result: Record MyTable
    begin
        Evaluate(Counter, Txt);
    end;

    procedure [|BuildWithBuiltInMethod|]() Result: Record MyTable
    begin
        Init();
    end;

    procedure [|BuildWithUserProcedure|]() Result: Record MyTable
    begin
        MyProcedure();
    end;
}
