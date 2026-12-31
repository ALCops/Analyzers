table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; "My Date"; Date) { }
        field(3; "My Time"; Time) { }
        field(4; "My DateTime"; DateTime) { }
    }

    procedure MyProcedure()
    var
        MyInteger: Integer;
    begin
        MyInteger := [|Date2DWY(Rec."My Date", 3)|];
        MyInteger := [|Date2DWY("My Date", 3)|];
    end;
}
