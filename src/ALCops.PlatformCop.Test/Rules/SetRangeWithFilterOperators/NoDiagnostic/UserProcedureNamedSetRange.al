table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }

    procedure SetRange(MyValue: Integer; MyFilter: Text)
    begin
    end;

    procedure MyProcedure()
    begin
        [|SetRange(1, '<>%1')|];
        [|Rec.SetRange(1, '<>%1')|];
    end;
}
