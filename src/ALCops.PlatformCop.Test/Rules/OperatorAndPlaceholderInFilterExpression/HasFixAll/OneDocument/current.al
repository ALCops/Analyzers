table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }

    procedure MyProcedure(MyValue: Text)
    begin
        Rec.SetFilter(MyField, [|'*%1*'|], MyValue);
        SetFilter(MyField, [|'*%1*'|], MyValue);
        if MyValue <> '' then SetFilter(MyField, [|'*%1*'|], MyValue) else Rec.SetFilter(MyField, [|'*%1*'|], MyValue);
    end;
}