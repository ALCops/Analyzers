codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyDate: Date;
        MyInteger: Integer;
    begin
        MyDate := [|DT2Date(this.GetDateTime())|];
        MyInteger := [|Date2DMY(this.GetDate(), 1)|];
    end;

    procedure GetDateTime(): DateTime
    begin
    end;

    procedure GetDate(): Date
    begin
    end;
}
