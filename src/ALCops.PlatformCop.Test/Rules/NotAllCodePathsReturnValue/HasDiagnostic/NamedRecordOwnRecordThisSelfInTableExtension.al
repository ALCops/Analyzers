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
        this."No." := 'A';
    end;

    procedure [|BuildWithVarArgument|](Txt: Text) Result: Record MyTable
    begin
        Evaluate(this.Counter, Txt);
    end;

    procedure [|BuildWithBuiltInMethod|]() Result: Record MyTable
    begin
        this.Init();
    end;

    procedure [|BuildWithUserProcedure|]() Result: Record MyTable
    begin
        this.MyProcedure();
    end;
}
