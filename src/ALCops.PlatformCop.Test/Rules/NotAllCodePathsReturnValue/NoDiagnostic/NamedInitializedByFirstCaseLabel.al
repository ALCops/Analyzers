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
    procedure [|Build|](No: Code[20]) Result: Record MyTable
    begin
        case true of
            Result.Get(No):
                ;
        end;
    end;
}
