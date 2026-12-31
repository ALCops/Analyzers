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

    procedure MyProcedure()
    var
        MyCodeList: List of [Code[10]];
    begin
        foreach [|"My Filter"|] in MyCodeList do;
    end;
}
