table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; "My Filter"; Code[10])
        {
            FieldClass = FlowFilter;
        }
    }

    procedure MyProcedure(MyText: Text)
    begin
        Evaluate(Rec.[|"My Filter"|], MyText);
        SetValue(Rec.[|"My Filter"|]);
    end;

    local procedure SetValue(var MyCode: Code[10])
    begin
        MyCode := '1';
    end;
}
