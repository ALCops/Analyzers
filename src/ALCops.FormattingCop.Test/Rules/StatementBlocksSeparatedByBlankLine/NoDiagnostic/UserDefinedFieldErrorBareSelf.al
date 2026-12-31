codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    begin
        Message('Start');
        [|FieldError|]();
    end;

    procedure FieldError()
    begin
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
    }

    procedure MyProcedure()
    begin
        Message('Start');
        [|FieldError|]("No.");
    end;

    procedure FieldError(Value: Code[20])
    begin
    end;
}

page 50100 MyPage
{
    SourceTable = MyTable;

    procedure MyProcedure()
    begin
        Message('Start');
        [|FieldError|]("No.");
    end;
}
