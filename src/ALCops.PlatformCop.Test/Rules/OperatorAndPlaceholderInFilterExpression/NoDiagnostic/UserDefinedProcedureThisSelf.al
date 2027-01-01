codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyValue: Text)
    var
        MyInteger: Integer;
    begin
        this.SetFilter(MyInteger, [|'*%1*'|], MyValue);
    end;

    procedure SetFilter(FieldNo: Integer; Expression: Text; NewValue: Text)
    begin
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}