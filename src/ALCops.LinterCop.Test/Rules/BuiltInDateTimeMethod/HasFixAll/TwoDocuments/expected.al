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
        MyDate := "My DateTime".Date();
        MyTime := Rec."My DateTime".Time();
        MyInteger := "My Date".Day() + Rec."My Date".Month();
    end;
}
/*EOD*/
codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyRecord: Record MyTable)
    var
        MyDate: Date;
    begin
        MyDate := MyRecord."My DateTime".Date();
    end;
}