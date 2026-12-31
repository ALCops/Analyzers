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
        MyDate: Date;
        MyTime: Time;
        MyInteger: Integer;
    begin
        MyDate := [|DT2Date("My DateTime")|];
        MyTime := [|DT2Time(Rec."My DateTime")|];
        MyInteger := [|Date2DMY("My Date", 1)|] + [|Date2DMY(Rec."My Date", 2)|];
    end;
}
/*EOD*/
codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyRecord: Record MyTable)
    var
        MyDate: Date;
    begin
        MyDate := [|DT2Date(MyRecord."My DateTime")|];
    end;
}