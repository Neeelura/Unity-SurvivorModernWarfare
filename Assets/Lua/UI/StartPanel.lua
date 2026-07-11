StartPanel = {}

StartPanel.btnStart = nil
StartPanel.btnContinue = nil
StartPanel.btnQuit = nil

function StartPanel:OnShow(panel)
    -- 寻找控件
    self.btnStart = panel:FindButton("btnStart")
    self.btnContinue = panel:FindButton("btnContinue")
    self.btnQuit = panel:FindButton("btnQuit")

    panel:AddButtonListener(self.btnStart, function ()
        UIManager:ShowPanel("HUDPanel", HUDPanel)
        SceneManager.LoadScene("GameScene")
        UIManager:ClosePanel("StartPanel")
    end)

    panel:AddButtonListener(self.btnContinue, function ()
        local data = SaveSystem.Load()
        if data.CanContinue then
            return
        end

        SaveSystem.IsContinueMode = true
        UIManager:ShowPanel("HUDPanel", HUDPanel)
        SceneManager.LoadScene("GameScene")
        UIManager:ClosePanel("StartPanel")
    end)
    
    panel:AddButtonListener(self.btnQuit, function ()
        Application.Quit()
    end)
end
