tableextension 50100 MyTableExtension extends MyTable
{
    fields
    {
        field(50100; MyExtensionField; Text[50]) { }
    }

    trigger OnAfterInsert()
    var
        MyValue: Text;
    begin
        SetFilter(MyField, [|'*%1*'|], MyValue);
        SetFilter(MyField, [|'@%1'|], MyValue);
        SetFilter(MyField, [|'?%1'|], MyValue);
        SetFilter(MyExtensionField, [|'*%1*'|], MyValue);
    end;

    procedure MyProcedure(MyValue: Text)
    begin
        SetFilter(MyField, [|'*%1*'|], MyValue);
        SetFilter(MyField, [|'@%1'|], MyValue);
        SetFilter(MyField, [|'?%1'|], MyValue);
        SetFilter(MyExtensionField, [|'*%1*'|], MyValue);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}