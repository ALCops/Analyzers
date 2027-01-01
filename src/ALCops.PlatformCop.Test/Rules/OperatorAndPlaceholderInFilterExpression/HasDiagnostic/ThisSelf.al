table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }

    trigger OnInsert()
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