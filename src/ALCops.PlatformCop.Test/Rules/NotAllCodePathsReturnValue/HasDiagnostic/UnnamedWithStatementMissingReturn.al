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
    procedure [|GetCounter|](var MyTable: Record MyTable): Integer
    begin
        with MyTable do
            if Counter > 0 then
                exit(Counter);
    end;

    procedure [|GetCounterWithBareExit|](var MyTable: Record MyTable): Integer
    begin
        with MyTable do begin
            if Counter = 0 then
                exit;
            exit(Counter);
        end;
    end;
}
