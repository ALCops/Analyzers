table 50100 MyTable
{
    fields
    {
        field(1; "No."; Integer) { }
        field(2; Name; Text[100]) { }
    }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure(Flag: Boolean; [|Name: Text|]): Text
    var
        MyRec: Record MyTable;
    begin
        exit(Flag ? MyRec.Name : '');
    end;
}
