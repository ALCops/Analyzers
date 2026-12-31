page 50100 MyPage
{
    SourceTable = MyTable;

    layout
    {
        area(Content)
        {
            field(DateControl; [|DT2Date(this.Rec."My DateTime")|]) { }
            field(DayControl; [|Date2DMY(this.Rec."My Date", 1)|]) { }
        }
    }

    trigger OnAfterGetRecord()
    var
        MyDate: Date;
        MyTime: Time;
        MyInteger: Integer;
    begin
        MyDate := [|DT2Date(this.Rec."My DateTime")|];
        MyTime := [|DT2Time(this.Rec."My DateTime")|];
        MyInteger := [|Date2DMY(this.Rec."My Date", 1)|];
        MyInteger := [|Date2DWY(this.Rec."My Date", 2)|];
        Evaluate(MyInteger, [|Format(this.Rec."My Time", 0, '<HOURS24>')|]);
    end;

    procedure MyProcedure()
    var
        MyDate: Date;
        MyTime: Time;
        MyInteger: Integer;
    begin
        MyDate := [|DT2Date(this.Rec."My DateTime")|];
        MyTime := [|DT2Time(this.Rec."My DateTime")|];
        MyInteger := [|Date2DMY(this.Rec."My Date", 1)|];
        MyInteger := [|Date2DWY(this.Rec."My Date", 2)|];
        Evaluate(MyInteger, [|Format(this.Rec."My Time", 0, '<HOURS24>')|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; "My Date"; Date) { }
        field(3; "My Time"; Time) { }
        field(4; "My DateTime"; DateTime) { }
    }
}
