table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Counter; Integer) { }
    }
}

codeunit 50100 MyCodeunit
{
    procedure [|BuildInSecondItem|](No: Code[20]) Result: Record MyTable
    var
        Found: Boolean;
    begin
        Found := No in ['X', Fill(Result)];
    end;

    procedure [|BuildInUpperBound|](No: Code[20]) Result: Record MyTable
    var
        Found: Boolean;
    begin
        Found := No in ['B' .. Fill(Result)];
    end;

    procedure [|BuildInCondition|](No: Code[20]) Result: Record MyTable
    begin
        if No in ['X', Fill(Result)] then;
    end;

    local procedure Fill(var MyTable: Record MyTable): Code[20]
    begin
        MyTable."No." := 'A';
        exit(MyTable."No.");
    end;
}
