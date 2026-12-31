codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyDate: Date;
        MyInteger: Integer;
    begin
        MyDate := [|DT2Date(GetDateTime())|];
        MyInteger := [|Date2DMY(GetDate(), 1)|];
    end;

    procedure GetDateTime(): DateTime
    begin
    end;

    procedure GetDate(): Date
    begin
    end;
}
