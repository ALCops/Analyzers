table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }

    procedure MyProcedure()
    begin
        // Pins a known false negative: the result is discarded, but assignment syntax is not reported yet.
        [|this.Find := '-'|];
    end;
}
