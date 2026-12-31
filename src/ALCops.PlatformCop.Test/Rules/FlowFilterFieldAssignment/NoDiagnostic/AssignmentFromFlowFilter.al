table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; "My Filter"; Code[10])
        {
            FieldClass = FlowFilter;
        }
        field(3; MyCode; Code[10]) { }
    }

    procedure MyProcedure()
    begin
        Rec.MyCode := Rec.[|"My Filter"|];
        MyCode := [|"My Filter"|];
    end;
}
