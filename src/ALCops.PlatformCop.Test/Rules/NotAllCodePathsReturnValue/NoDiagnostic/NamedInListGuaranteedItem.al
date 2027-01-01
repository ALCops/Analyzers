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
    procedure [|BuildInFirstItem|](No: Code[20]) Result: Record MyTable
    var
        Found: Boolean;
    begin
        Found := No in [Fill(Result), 'X'];
    end;

    procedure [|BuildInLowerBound|](No: Code[20]) Result: Record MyTable
    var
        Found: Boolean;
    begin
        Found := No in [Fill(Result) .. 'X'];
    end;

    procedure [|BuildInValue|]() Result: Record MyTable
    var
        Found: Boolean;
    begin
        Found := Fill(Result) in ['X', 'Y'];
    end;

    procedure [|BuildNextToShortCircuit|](No: Code[20]; A: Boolean; B: Boolean) Result: Record MyTable
    var
        Found: Boolean;
    begin
        Found := Result.Get(No) in [A or B];
    end;

    local procedure Fill(var MyTable: Record MyTable): Code[20]
    begin
        MyTable."No." := 'A';
        exit(MyTable."No.");
    end;
}
