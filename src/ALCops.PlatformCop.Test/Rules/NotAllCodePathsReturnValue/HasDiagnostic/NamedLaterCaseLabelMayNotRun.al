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
    procedure [|BuildInSecondLine|](No: Code[20]; Skip: Boolean) Result: Record MyTable
    begin
        case true of
            Skip:
                ;
            Result.Get(No):
                ;
        end;
    end;

    procedure [|BuildInSecondLabel|](No: Code[20]; Skip: Boolean) Result: Record MyTable
    begin
        case true of
            Skip, Result.Get(No):
                ;
        end;
    end;
}
