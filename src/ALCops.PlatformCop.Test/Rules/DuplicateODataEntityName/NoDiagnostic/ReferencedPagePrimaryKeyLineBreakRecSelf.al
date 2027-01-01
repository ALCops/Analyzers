// The base page is declared in DependencyProject/ReferencedPagePrimaryKeyLineBreakRecSelf.al
pageextension 50100 MyPageExt extends MyPage
{
    layout
    {
        addlast(Lines)
        {
            field([|Primary_Key|]; Rec.MyField) { }
        }
    }
}
