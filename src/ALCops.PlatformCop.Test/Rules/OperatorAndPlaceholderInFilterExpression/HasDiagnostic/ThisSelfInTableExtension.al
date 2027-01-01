tableextension 50100 MyTableExtension extends MyTable
{
    trigger OnAfterInsert()
    var
        MyValue: Text;
    begin
        this.SetFilter(MyField, [|'*%1*'|], MyValue);
        this.SetFilter(MyField, [|'@%1'|], MyValue);
        this.SetFilter(MyField, [|'?%1'|], MyValue);
    end;

    procedure MyProcedure(MyValue: Text)
    begin
        this.SetFilter(MyField, [|'*%1*'|], MyValue);
        this.SetFilter(MyField, [|'@%1'|], MyValue);
        this.SetFilter(MyField, [|'?%1'|], MyValue);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}